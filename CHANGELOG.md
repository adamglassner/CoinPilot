# Changelog

## 1.7.2 — 2026-11-29

- **WillowWallet is now LedgerHawk**, to match the other Bytehawk Studio apps. It's the same app with all your data:
  your budgets, accounts, settings, PIN, Windows Hello and sync carry over by themselves. The program is now
  LedgerHawk.exe, and the Start Menu and desktop shortcuts are renamed. If "Run in the background" is on, it keeps
  starting with Windows under the new name.
- The sync server is now **LedgerHawk Server**. Your existing WillowWallet Server keeps working; no need to change it.

## 1.7.1 — 2026-11-17

- Keeps WillowWallet for Windows on the same version as the Android fix (1.7.0 didn't start on Android). Nothing
  changes here.

## 1.7.0 — 2026-11-17

- **Forecast.** Where your money is headed: your expected balance every day to the end of the month (or 30, 60 or 90
  days), from your paychecks, bills, budgets, debts and savings. It says whether you'll end over, short or right on
  target, shows the likely range and the lowest point, and what moves the number most. Try **what-ifs** (a one-time
  expense, extra money, skipping a bill, a different budget) without saving anything. Budgets you usually go over are
  forecast at what you usually spend.
- **Safe to spend**: how much you can spend beyond your budgets until the next payday, on the dashboard and Forecast.
- **Bill calendar balances**: each day shows your expected balance, and paydays show up too.
- **Sinking funds** (Goals): set aside a little each month for costs that come around every year, like car
  registration or holidays. "I paid it" starts saving for next time.
- **Spending alerts**, on the dashboard ("Heads up") and as notifications: a budget at 80% (or 70/90%), going over,
  a bill whose price changed (one tap updates the bill), unusually big charges, and a forecast dip. Settings →
  Reminders.
- **Paycheck planner** (Income): what each paycheck needs to cover until the next one, and what's left over.
- **This year vs last** and a **Monthly report** (your month on one page) on Reports.
- **Receipts**: scan a receipt and WillowWallet reads the store, total and date with Windows' own text recognition, on this PC. Every receipt is kept
  on the new Receipts page by year, and can be copied to Taxes.
- **Household**: name who shares expenses and how they're split, pick who paid each transaction, and see who owes whom.
- **Calculator**: Calculator in the sidebar (or Ctrl+K) opens a calculator beside it. Type on the keyboard; copy the
  result.
- The monthly report prints, or saves as a PDF with "Microsoft Print to PDF".

## 1.6.1 — 2026-11-16

- Keeps WillowWallet for Windows on the same version as the other apps. In WillowWallet for Android you can now choose
  which pages are in the bottom bar, and its labels no longer get cut off with a large font size. Nothing changes
  here.

## 1.6.0 — 2026-11-16

- **Unlock with Windows Hello.** With a PIN or password on, Settings → Security → **Use Windows Hello** lets you unlock
  with your fingerprint, face or Windows PIN. WillowWallet asks for it as soon as the lock screen opens; your PIN or
  password and recovery key still work. The key it uses stays on this PC for your Windows account only (never in a
  backup or synced).
- **What's new** in the app: Settings → About → What's new, and once after each update.
- **WillowWallet for Mac and Linux** are here, with the same features and a sidebar like this app. Get them from the
  same GitHub release (.dmg for Mac, .AppImage or .tar.gz for Linux).
- **One version number for everything.** WillowWallet for Windows, Mac, Linux and Android, and WillowWallet Server,
  are all 1.6.0 and will stay in step from now on.
- Requires Windows 10 version 1809 or later.

## 1.5.1 — 2026-11-16

- **Fixed:** "Skip ▾" on Subscriptions you could cut didn't open its menu. It now offers "Skip for this month" and
  "Don't suggest it again".
- **Backups move between the PC and the phone.** A backup made in WillowWallet for Android (0.3.0 and later) restores
  here with Settings → Restore, and a backup made here restores on the phone (protected ones too, with the same PIN,
  password or recovery key).

## 1.5.0 — 2026-11-16

- **Subscriptions you could cut.** The Budgets page now suggests subscriptions to cancel, with how much each would
  save a month and a year. It looks at subscriptions on your Bills page and repeating charges it finds in your
  transactions, and suggests:
  - services that overlap (three streaming services, two music apps, two cloud storage plans): keep the one you pay
    most for, cut the others;
  - subscriptions whose price went up;
  - a yearly renewal coming up in the next 45 days;
  - the biggest ones when your Subscriptions budget is over, and pricey ones ($15 a month or more).
- Each suggestion has **I canceled it** (removes the bill, stops watching for the charge), **How to cancel** and
  **Skip ▾**: **Skip for this month** (it can come back next month) or **Don't suggest it again**. "Show skipped"
  brings skipped ones back.
- Repeating charges are still found after a price change.

## 1.4.0 — 2026-11-16

- **Income.** A new Income page for your paycheck and other money that comes in regularly (a side job, benefits,
  child support): how much, how often (weekly, every 2 weeks, twice a month, monthly or once) and the next payday.
  - **Same amount every time:** added to Transactions automatically on payday (or, if you prefer, you confirm it).
  - **Changes each time:** on payday WillowWallet asks how much came in, and adds that.
  - The page shows what came in this month, what's still coming, expected income per month and the next payday.
    "Add one-time income" records a refund, a gift or a one-off job.
  - Budget templates start from your expected income, and Get started now sets up your paycheck (amount, how often,
    next payday) instead of asking for one monthly number.
- **Payment apps.** A new account type, Payment app, with one click for **PayPal**, **Venmo**, **Cash App** and
  **Apple Cash** (in Add account and Get started).
- **Import from payment apps.** PayPal, Venmo and Cash App activity downloads (CSV) are recognized: the right
  columns are picked, Venmo shows who you paid or who paid you, pending/failed/canceled payments are skipped, and the
  matching account is chosen for you.

## 1.3.0 — 2026-11-16

- **Get started.** The first time WillowWallet opens with no data, a full-window setup walks you through it, one
  step at a time: your accounts and today's balances, your take-home pay and budgets from it (50/30/20 or starter
  amounts), the bills you pay regularly (rent, utilities, insurance, subscriptions… tick them and enter the amount and
  due day), the loans and cards you're paying off (each with a recurring monthly bill), and a PIN or password. Every
  step can be skipped, and you can go back to change what you entered. The first screen also offers connecting to
  your WillowWallet Server or restoring a backup instead.
- **Run Get started again** any time from Settings → Your data, or "Set up step by step" on the Dashboard.
- **Delete all data** in Settings → Your data: empties WillowWallet after saving a backup to Documents\WillowWallet
  backups (unless you say not to). When you sync, choose **only on this PC** (it stops syncing; your server keeps
  everything) or **everywhere**. Then Get started opens so you can begin again.
- **Switching to sync:** connecting a PC that already has data now asks up front what to do with it: **upload it to
  the server** (combined with anything already there) or **don't upload it** (use the server's data; this PC's is
  backed up first). The button says "Sign in and upload" so it's clear what happens.
- Receipts and tax files that nothing uses any more are removed from the server when syncing.

## 1.2.0 — 2026-11-16

**Debts and their monthly bills, linked.** A loan or card payment is both a debt and a recurring bill; now they're one thing.

- **Add debt** can set up the payment as a **recurring monthly bill** in the same step: its due date and the account
  it's paid from. It shows on the Bills page with reminders like any other bill.
- **Mark paid** on that bill lowers the debt's balance (recorded once, under Debt payments). When the debt is paid
  off, the bill ends by itself, and the last payment is only what was left.
- Any bill can be linked with **Pays down a debt** in the bill's settings, and the Debts page offers **Add a recurring
  monthly bill** for a debt that doesn't have one.
- Each debt on the Debts page shows its bill and when it's next due; each linked bill shows how much is left on its
  debt. Recording a payment on the Debts page near the due date counts as that month's bill, so it isn't paid twice.
- Ordinary bills (car insurance, subscriptions, utilities, rent) work as before.

## 1.1.0 — 2026-11-15

**Sync with your phone, through a server you run yourself.** Optional: without it, WillowWallet works exactly as before.

- **Sync & Devices** (no longer "coming soon"): connect to a **WillowWallet Server**, create an account (with an
  invite code if the server asks for one) or sign in. Everything is synced: transactions, budgets, accounts, debts,
  bills, goals, categories and rules, tax documents, settings, receipts and tax files.
- **End-to-end encrypted.** Your data is locked with a key made from your sync password before it leaves the PC.
  The server stores it but can't read it. A **recovery key** gets you back in if you forget the password.
- **Works offline.** Everything stays on this PC too. WillowWallet syncs a few seconds after each change and every
  minute; when the server can't be reached it keeps your changes and catches up later.
- **Newest edit wins** when the same thing was changed on two devices. Deletes reach every device.
- **Combine or replace** when connecting a PC that already has data: merge it with what's on the server, or use
  only the server's copy.
- **Devices:** see the devices on your account, sign one out, change your password, or stop syncing (your data
  stays on the PC). The sidebar and status bar show whether you're synced.
- New icons for devices, servers and invites.

## 1.0.4 — 2026-11-14

- The calendar that opens from a date field now uses WillowWallet's design and your color theme (light or dark)
  instead of the plain white Windows calendar.

## 1.0.3 — 2026-11-14

A more modern look for icons and dates.

- **New icons everywhere:** rounded, modern icons (Microsoft's Fluent UI System Icons) replace the old Windows 10 set
  in the sidebar, page headers, buttons and dialogs. The selected section's icon is solid.
- **Date fields:** match the other text boxes, with a clean calendar button and dates written out
  ("Tuesday, December 1, 2026").
- **Date picker calendar:** a rounded card with round day buttons; today is ringed and the chosen day is filled
  with your theme color. Click the month name to jump to another month or year.
- **Bills calendar:** today in a filled circle, days from the months on either side, a colored dot on each bill
  (due, due soon, overdue, paid), "+N more" on busy days and a key underneath.

## 1.0.2 — 2026-11-13

**CoinPilot is now WillowWallet.** Same app, same icon, new name.

- The program is now `WillowWallet.exe`, with Start Menu and desktop shortcuts under the new name. Updating from
  CoinPilot (installer or the Bytehawk Studio Launcher) replaces the old program and shortcuts.
- Your data moves from `%AppData%\CoinPilot` to `%AppData%\WillowWallet` the first time WillowWallet opens. Nothing
  else changes: budgets, transactions, receipts, tax documents and your PIN/password all carry over. Older
  "CoinPilot backup" files still restore.
- "Run in the background" (start with Windows) is updated to the new program automatically.

## 1.0.1 — 2026-11-13

A more modern look.

- **New dialogs:** every add/edit window is now a floating card with rounded corners, a soft shadow, an icon, its own
  close button and a quick fade-in, and CoinPilot dims behind it. Mistakes show as a clear banner, Delete has an icon,
  and warnings (like restoring a backup) get a red badge. Tall dialogs fit small laptop screens.
- **Big numbers fit:** amounts on the summary tiles shrink to fit instead of being cut off with "…".
- **Goals:** names get their own line, and the milestone chips wrap instead of running off the card.
- **Transactions:** the search box no longer runs under the Filters button, and dates show in full.
- Screenshots of every page and dialog are published to the `screenshots` branch with each build.

## 1.0.0 — 2026-11-13

CoinPilot 1.0: everything is finished except syncing with the mobile app (and the sign-in that goes with it).

**New**
- **Taxes:** a safe place for tax documents (W-2s, 1099s, your filed return, receipts), organized by tax year, with a
  checklist of the common forms. Add files with a button or by dragging them onto the page; open or save a copy any time.
  CoinPilot keeps its own copy, so the documents are safe even if you delete the originals.
- **PIN or password protection:** encrypts everything CoinPilot saves (transactions, accounts, receipts and tax documents)
  with AES-256. You unlock CoinPilot when you open it, it can lock itself after a few minutes away, and a one-time
  **recovery key** gets you in if you forget the PIN/password. Change or turn it off in Settings → Security.
- **Color themes:** Pine (the original green), Ocean, Lagoon, Indigo, Plum, Rose, Ember and Graphite, each in light and dark.

**Transactions**
- **Import bank and card statements** (CSV from any bank, OFX and QFX). CoinPilot guesses the columns, previews the
  transactions, skips ones you already have, categorizes them, and can update the account's balance from the statement.
- **Automatic categories:** CoinPilot remembers the category you use for each payee, and you can add rules
  ("payee contains STARBUCKS → Coffee"). Tick "Always use this category" when adding a transaction to make a rule.
- **Split** a transaction across several categories.
- **Transfers** between accounts (like paying off a credit card) that don't count as spending or income.
- **Tags**, **filters** (type, category, account, tag) and **receipts** (attach a photo or PDF).
- Ctrl+N adds a transaction from anywhere; Ctrl+F searches.

**Budgets**
- **Rollover:** leftover money (or overspending) carries into next month.
- **Templates:** 50/30/20, zero-based (from what you've spent) or starter amounts.
- **One-month amounts** and **Copy last month**, plus "left to assign" (income minus budgeted).

**Accounts, bills, goals, reports**
- Accounts: **net worth over time** chart and **Transfer money**.
- Bills: **reminders** (Windows notifications; CoinPilot can run in the background and start with Windows),
  a **calendar** view, and **possible subscriptions** found in your transactions that aren't on your bills list.
- Goals: **progress rings**, **milestones** (25/50/75/100%) and **linking a goal to a savings account**.
- Reports: **net worth**, a **Year in review**, and **Print / PDF**.

**Settings and polish**
- **Currency** (dollar, pound, euro, rupee, yen and more) and **budget month start day** (budget from payday to payday).
- **Your own categories and subcategories** (rename, hide, add) and rules, in Settings → Categories.
- **Back up and restore** everything (including receipts and tax documents) as one .zip, and export all transactions.
- A welcome checklist for new users, redesigned controls (inputs, dropdowns, check boxes, scrollbars, menus), smooth page
  transitions, hover effects, keyboard shortcuts, CoinPilot remembers its window size and position, and opening it
  again brings the running window to the front.

## 0.3.0 — 2026-11-13

Every section now works except sync with the mobile app.

- **Accounts:** add checking, savings, credit cards, cash and investment accounts with a balance as of a date.
  Balances then update from your transactions. Shows net worth (accounts minus card balances and debts), lists
  account names used in transactions that aren't set up yet ("Set up"), and keeps closed accounts out of the way.
  Renaming an account renames it in its transactions and bills. New transactions pick from your accounts.
- **Debts (new):** track credit cards and loans with the amount owed, interest rate (APR) and minimum payment.
  Record payments (optionally added to Transactions under the new **Debt payments** category). A payoff plan
  shows your debt-free date and the interest you'll pay, using **avalanche** (highest rate first) or **snowball**
  (smallest balance first) with an optional extra monthly amount, and compares the two.
- **Bills:** add bills and subscriptions with an amount, due date and schedule (weekly, every 2 weeks, monthly,
  every 3 months, yearly or one time). See what's overdue, due soon and still to pay this month, plus your monthly
  bill and subscription totals. **Mark paid** adds the payment to Transactions and moves the bill to its next due date.
- **Goals:** savings goals with a target amount and optional date, progress bars, add or take out money, and the
  monthly amount needed to hit the date.
- **Reports:** income vs. spending by month, spending by category with percentages, a month-by-month table with
  savings rate, and averages for the last 3, 6 or 12 months or this year. **Export** saves the table as CSV.
- **Dashboard:** new "Coming up" (bills due in the next two weeks) and "Goals" cards.
- New spending categories: **Debt payments** and **Savings**.
- The sidebar scrolls on short windows.

## 0.2.0 — 2026-11-13

The first two features are here: **Transactions** and **Budgets**. Everything is saved on this PC.

- **Transactions:** add spending and income with amount, payee, category, account, date and a note. Click any
  transaction to edit or delete it. Browse month by month, search by payee, category, account, note or amount,
  and see the month's spent, income and net totals. **Export** saves the month as a CSV file that opens in Excel.
- **Budgets:** set a monthly amount for any spending category (a suggested amount fills in to start). Each budget
  shows spent, left and a progress bar that turns amber at 85% and red when you go over. The page totals what's left
  to spend and lists spending that isn't covered by a budget, with a one-click "Budget it".
- **Dashboard** now shows your real numbers for this month instead of sample data: left to spend, spent, income,
  net, your budgets (closest to their limit first), spending by week and your latest transactions.
- **Settings → Your data** shows where your data is saved, with an Open data folder button.
- Data lives in `%AppData%\CoinPilot\data\`. Uninstalling keeps it.

## 0.1.1 — 2026-11-11

- New app icon: a gold coin stamped with the CoinPilot heading arrow.

## 0.1.0 — 2026-11-11

First preview of CoinPilot for Windows: the app's shell.

- Sidebar with Dashboard, Transactions, Budgets, Goals, Accounts, Bills, Reports and Sync & Devices.
- Dashboard preview built from the CoinPilot mockup, with sample data: left to spend, spent, income, savings
  toward goals, budget progress bars, spending by week and recent transactions.
- Every other section is a "coming soon" page that describes what it will do and lists its planned features.
- Light and dark mode (sidebar toggle, or Settings → Appearance, including "Match Windows").
- Installer and portable zip, installable and updatable from the Bytehawk Studio Launcher.
