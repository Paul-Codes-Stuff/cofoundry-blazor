// The Hangfire dashboard in the Blazor admin (Cofoundry.Plugins.BackgroundTasks.Hangfire.Admin.Blazor): its address,
// links, and who can view it or manage jobs. Needs a site with the plugin and its dashboard turned on, which the sandbox
// isn't (Hangfire would add its tables to the database and start running jobs): see "Hangfire dashboard" in SKILL.md.
//   ADMIN_USER=... ADMIN_PASS=... MAIL_DIR=<site>/App_Data/Emails node hangfire-test.js <base url> <admin directory>
// Creates three roles and three users, and deletes them at the end (soft-deleted user rows remain). KEEP=1 keeps them.
const path = require('path');
const { chromium } = require('playwright-core');
const { readMail } = require('./mail');

const base = process.argv[2] || 'http://localhost:5023';
const root = '/' + (process.argv[3] || 'admin-next');
const dashboard = root + '/hangfire';
const outDir = process.env.OUT_DIR || path.join(require('os').tmpdir(), 'blazor-admin-run');
const stamp = Date.now().toString(36);
let failures = 0;

(async () => {
  const browser = await chromium.launch({ channel: 'chrome', headless: true });
  const open = async () => {
    const context = await browser.newContext({ baseURL: base, viewport: { width: 1300, height: 900 } });
    // For clickNav: remembers any "not found" message, across page loads.
    await context.addInitScript(() => new MutationObserver(() => {
      const message = (document.body?.innerText || '').match(/[^\n]*could not be found[^\n]*/i);
      if (message) sessionStorage.setItem('not-found', message[0]);
    }).observe(document, { childList: true, subtree: true, characterData: true }));
    return context.newPage();
  };
  const settle = async (page, ms = 1200) => { await page.waitForLoadState('networkidle'); await page.waitForTimeout(ms); };
  const text = async page => (await page.locator('body').innerText()).replace(/\s+/g, ' ').trim();
  const field = (page, label) => page.locator('.page-body').getByLabel(label, { exact: true });
  const button = (page, scope, label) => page.locator(`${scope} button:text-is("${label}"), ${scope} input[type=submit][value="${label}"]`).first();
  const step = async (name, page, fn) => {
    try { await fn(); console.log('[PASS] ' + name); }
    catch (e) { failures++; console.log(`[FAIL] ${name}: ${e.message.split('\n')[0]}`); await page.screenshot({ path: path.join(outDir, 'fail-' + name.replace(/\W+/g, '-') + '.png') }).catch(() => {}); }
  };
  const submit = page => Promise.all([page.waitForNavigation(), page.click('input[type=submit]')]);
  const signIn = async (page, user, pass) => { await page.goto(root + '/auth/login'); await page.fill('#Username', user); await page.fill('#Password', pass); await submit(page); };
  // Asks Hangfire to run the recurring jobs, as its "Trigger now" button does, whatever buttons the page shows.
  const trigger = page => page.evaluate(async url => {
    const doc = new DOMParser().parseFromString(await (await fetch(url)).text(), 'text/html');
    const meta = name => doc.querySelector(`meta[name="${name}"]`)?.content;
    const body = new URLSearchParams([...doc.querySelectorAll('.js-jobs-list-checkbox')].map(b => ['jobs[]', b.value]));
    // View-only pages have no checkboxes. The job's name doesn't matter: the request should be refused first.
    if (![...body].length) body.append('jobs[]', 'any');
    const headers = { 'Content-Type': 'application/x-www-form-urlencoded' };
    if (meta('csrf-header')) headers[meta('csrf-header')] = meta('csrf-token');
    return { status: (await fetch(url + '/trigger', { method: 'POST', headers, body })).status, token: !!meta('csrf-token') };
  }, dashboard + '/recurring');

  // Clicks a nav link and returns the documents loaded and any "not found" message shown on the way. The admin's router
  // handles links under the base href, so one that isn't its own page used to flash that message, then load.
  const clickNav = async (page, selector) => {
    await page.goto(root + '/pages'); await settle(page);
    await page.evaluate(() => sessionStorage.removeItem('not-found'));
    const loads = [];
    const onRequest = r => { if (r.isNavigationRequest() && r.frame() === page.mainFrame()) loads.push(new URL(r.url()).pathname); };
    page.on('request', onRequest);
    // The link is in a hover menu; a script click still goes through Blazor's navigation.
    await page.locator(selector).first().evaluate(a => a.click()); await settle(page);
    page.off('request', onRequest);
    return { loads, notFound: await page.evaluate(() => sessionStorage.getItem('not-found')), path: new URL(page.url()).pathname };
  };

  const admin = await open();
  await step('signed out: sent to sign in, then back to the dashboard', admin, async () => {
    await admin.goto(dashboard + '/recurring');
    if (!admin.url().includes(root + '/auth/login?ReturnUrl=')) throw new Error('went to ' + admin.url());
    const post = await admin.request.post(dashboard + '/stats', { maxRedirects: 0 });
    if (post.status() !== 401) throw new Error('signed out post: ' + post.status());
    await admin.fill('#Username', process.env.ADMIN_USER); await admin.fill('#Password', process.env.ADMIN_PASS); await submit(admin);
    if (new URL(admin.url()).pathname !== dashboard + '/recurring') throw new Error('after signing in: ' + admin.url());
    if (!/Recurring Jobs/.test(await text(admin))) throw new Error((await text(admin)).slice(0, 200));
  });

  await step('super admin: menu link, back link and running a job', admin, async () => {
    await admin.goto(root + '/pages'); await settle(admin);
    const titles = await admin.locator('nav .category.settings .result a').allTextContents();
    if (titles.filter(t => t === 'Hangfire').length !== 1 || titles[titles.length - 1] !== 'Hangfire') throw new Error('settings menu: ' + titles.join(', '));
    for (const url of [dashboard, root + '/account']) {
      const click = await clickNav(admin, `nav .result a[href="${url}"]`);
      if (click.loads.length !== 1 || click.notFound || click.path !== url) throw new Error('clicking ' + url + ': ' + JSON.stringify(click));
    }
    const heading = await clickNav(admin, 'nav .category.settings > a');
    if (heading.path !== root + '/settings') throw new Error('Settings heading: ' + JSON.stringify(heading));
    await admin.goto(dashboard);
    await admin.screenshot({ path: path.join(outDir, 'hangfire-1-dashboard.png') });
    const back = await admin.locator('a:has-text("Back to site")').first().getAttribute('href');
    if (back !== root) throw new Error('back link: ' + back);
    await admin.goto(dashboard + '/recurring');
    if (!(await admin.locator('button:has-text("Trigger now")').count())) throw new Error('no Trigger now button');
    const result = await trigger(admin);
    if (result.status !== 204) throw new Error('trigger: ' + JSON.stringify(result));
  });

  // Permission checkbox ids are "permission" + permission code + entity code. Everyone can use Pages, which also needs
  // directories and templates, and rewrite rules, which Cofoundry reads as the user before showing any "not found" page.
  const editor = ['COMREDCOFPGE', 'COMMODCOFPGE', 'COMREDCOFDIR', 'COMREDCOFPTL', 'COMREDCOFRWR'];
  const people = {
    dave: editor,
    viewer: [...editor, 'COMREDHNGDSH'],
    manager: [...editor, 'COMREDHNGDSH', 'HNGJOBHNGDSH'],
  };
  const pages = {};
  for (const [name, permissions] of Object.entries(people)) {
    await step(`create ${name}`, admin, async () => {
      await admin.goto(root + '/roles/new'); await settle(admin);
      const title = field(admin, 'Title:'); await title.fill(`hf-${name}-${stamp}`); await title.blur();
      const area = field(admin, 'User Area:'); if (await area.count()) await area.selectOption({ label: 'Cofoundry' });
      if (!(await admin.locator('#permissionHNGJOBHNGDSH').isDisabled())) throw new Error('Manage Jobs can be ticked without Read');
      for (const id of permissions) { await admin.locator('#permission' + id).check(); await admin.waitForTimeout(400); }
      if (name === 'manager') await admin.screenshot({ path: path.join(outDir, 'hangfire-2-role.png'), fullPage: true });
      await button(admin, '.page-actions', 'Save').click(); await admin.waitForURL(new RegExp(root + '/roles$'), { timeout: 15000 });

      const email = `hf-${name}-${stamp}@example.com`, password = `Hangfire-${stamp}-${name}`, since = Date.now() - 1000;
      await admin.goto(root + '/users/COF/new'); await settle(admin);
      const display = field(admin, 'Display Name:'); if (await display.count()) { await display.fill(`hf-${name}`); await display.blur(); }
      await field(admin, 'Email:').fill(email); await field(admin, 'Email:').blur();
      await field(admin, 'Role:').selectOption({ label: `hf-${name}-${stamp}` });
      await button(admin, '.page-actions', 'Save').click(); await admin.waitForURL(new RegExp(root + '/users/COF$'), { timeout: 15000 });
      const temporary = (await readMail(email, /account has been created/, since)).match(/temporary password is: (\S+)/)[1];
      const page = pages[name] = await open();
      await signIn(page, email, temporary);
      await page.fill('#Username', email); await page.fill('#OldPassword', temporary); await page.fill('#NewPassword', password); await page.fill('#ConfirmNewPassword', password);
      await submit(page);
      await signIn(page, email, password); await page.goto(root + '/pages'); await settle(page);
      if (!/Sign Out/i.test(await text(page)) || /unexpected error/.test(await text(page))) throw new Error((await text(page)).slice(0, 300));
      if (process.env.KEEP) console.log(`       ${email} / ${password}`);
    });
  }

  // The Settings heading also links to its first module, which can be this one, so look for the link by its text too.
  const link = page => page.locator(`nav a[href="${dashboard}"]:text-is("Hangfire")`).count();
  if (pages.dave) await step('dave (no permission): no menu link, and refused at every address', pages.dave, async () => {
    if (await pages.dave.locator(`nav a[href*="hangfire" i]`).count()) throw new Error('menu link shown');
    for (const url of [dashboard, dashboard + '/recurring', dashboard.toUpperCase(), '/admin/hangfire']) {
      const res = await pages.dave.goto(url);
      if (/Recurring Jobs/.test(await text(pages.dave))) throw new Error('dashboard shown at ' + url);
      if (url.toLowerCase().startsWith(dashboard) && res.status() !== 403) throw new Error(`${url}: ${res.status()}`);
    }
    const result = await trigger(pages.dave);
    if (result.status !== 403) throw new Error('trigger: ' + JSON.stringify(result));
  });

  if (pages.viewer) await step('viewer: sees the dashboard but cannot run anything', pages.viewer, async () => {
    if (await link(pages.viewer) !== 1) throw new Error('no menu link');
    // This user's Settings menu is My Account (everyone has it) and Hangfire. The heading must not open Hangfire.
    const heading = await clickNav(pages.viewer, 'nav .category.settings > a');
    if (heading.path !== root + '/account' || heading.loads.length !== 1 || heading.notFound) throw new Error('Settings heading: ' + JSON.stringify(heading));
    await pages.viewer.goto(dashboard + '/recurring');
    if (!/Recurring Jobs/.test(await text(pages.viewer))) throw new Error((await text(pages.viewer)).slice(0, 200));
    if (await pages.viewer.locator('button:has-text("Trigger now"), .js-jobs-list-checkbox').count()) throw new Error('action buttons shown');
    await pages.viewer.screenshot({ path: path.join(outDir, 'hangfire-3-viewer.png') });
    const result = await trigger(pages.viewer);
    // With a valid token, so it's the read-only check that refuses it (a bad token is a 403).
    if (result.status !== 401 || !result.token) throw new Error('trigger: ' + JSON.stringify(result));
  });

  if (pages.manager) await step('manager: can run jobs', pages.manager, async () => {
    if (await link(pages.manager) !== 1) throw new Error('no menu link');
    await pages.manager.goto(dashboard + '/recurring');
    if (!(await pages.manager.locator('button:has-text("Trigger now")').count())) throw new Error('no Trigger now button');
    const result = await trigger(pages.manager);
    if (result.status !== 204) throw new Error('trigger: ' + JSON.stringify(result));
  });

  if (!process.env.KEEP) await step('cleanup: users and roles', admin, async () => {
    const remove = async (list, find) => {
      await admin.goto(root + list); await settle(admin);
      for (let i = 0; i < 3 && await admin.locator('table.table a', { hasText: find }).count(); i++) {
        await admin.locator('table.table a', { hasText: find }).first().click(); await settle(admin);
        if (list === '/users/COF') {
          // A role can't be deleted while a deleted user still has it.
          await button(admin, '.page-actions', 'Edit').click(); await admin.waitForTimeout(800);
          const role = field(admin, 'Role:'); await role.selectOption({ label: (await role.locator('option').allInnerTexts()).find(r => /Super Administrator/.test(r)) });
          await button(admin, '.page-actions', 'Save').click(); await settle(admin, 2000);
        }
        await button(admin, '.page-actions', 'Delete').click(); await admin.waitForTimeout(800);
        await admin.click('.modal .main-cta'); await settle(admin, 2000);
        await admin.goto(root + list); await settle(admin);
      }
      if (await admin.locator('table.table a', { hasText: find }).count()) throw new Error('left behind in ' + list);
    };
    // Listed by display name, or by email on a site without display names.
    await remove('/users/COF', new RegExp(`^\\s*hf-(dave|viewer|manager)(-${stamp}@example\\.com)?\\s*$`));
    await remove('/roles', new RegExp(`^\\s*hf-(dave|viewer|manager)-${stamp}\\s*$`));
  });

  await browser.close();
  console.log(failures ? `[done] ${failures} step(s) failed` : '[done] ok');
  process.exit(failures ? 1 : 0);
})().catch(e => { console.log('[FAIL] ' + e.message); process.exit(1); });
