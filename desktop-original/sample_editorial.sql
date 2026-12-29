-- WebStudio sample: Editorial template (clean magazine-style page with a serif headline, mixed colours Cream + Ink + Burnt Orange).
-- Pictures are left empty: the hero shows a coloured gradient until you add a Hero image (Look and Sections tab).
USE webstudio;

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Halden Ops', 'halden.example', 'Halden Ops | Your back office, handled',
  'We run invoicing, payroll and reporting for small teams so you can get back to the work you love.', 'mix:#f3eee3,#111111,#d85416',
  'Halden Ops started with one accountant and a simple idea: small teams should not lose evenings to paperwork.\nToday we look after the back office for growing businesses, with one person who knows your name and a clear monthly price.\n# How we work\nWe agree the scope, set it up in a week and report to you every month.',
  'Your back office, *handled.*', '+256 700 000 000', '256700000000', 'hello@halden.example', 'Kampala, Uganda', 'Mon-Fri 8:00am-6:00pm', 'UGX', 'Editorial',
  '2019', 'NOW ONBOARDING', '', '', 'Why *Halden.*', 'Ready when *you are.*',
  'Tell us what is eating your week and we will reply the same day.', 1, 0,
  'None', '', 0, 0, 0);
SET @h = LAST_INSERT_ID();

INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@h, 'highlight', 'Invoicing', '', '', '', 0),
(@h, 'highlight', 'Payroll', '', '', '', 1),
(@h, 'highlight', 'Reporting', '', '', '', 2),
(@h, 'highlight', 'Scheduling', '', '', '', 3),
(@h, 'highlight', 'Support', '', '', '', 4),
(@h, 'feature', 'Same day', 'Every message gets a reply before close of business', '', '', 0),
(@h, 'feature', 'One price', 'A clear monthly fee with no surprise extras', '', '', 1),
(@h, 'feature', 'Always on', 'Your books are never more than a day behind', '', '', 2),
(@h, 'collection', 'Money in', 'Invoices sent, chased and reconciled', '', '', 0),
(@h, 'collection', 'Money out', 'Bills, payroll and tax set-asides', '', '', 1),
(@h, 'collection', 'Clarity', 'A one-page report every month', '', '', 2),
(@h, 'lookbook', 'Monthly report', 'One page, plain language', '', '', 0),
(@h, 'lookbook', 'Payroll run', 'Done by the 25th', '', '', 1),
(@h, 'lookbook', 'Year-end', 'Tax-ready files', '', '', 2);

INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@h, 'Starter', 'Up to 5 people', 450000, '', '', 0),
(@h, 'Growth', 'Up to 25 people', 1200000, 'Popular', '', 1),
(@h, 'Scale', 'Unlimited', 2800000, '', '', 2);
