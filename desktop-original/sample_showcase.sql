-- WebStudio samples: the three motion templates (Orbit 3D, Kinetic, Glass) with mixed colours.
-- Pictures are left empty so the pages show coloured gradients; add images in the editor (or let Make Images fill them).
USE webstudio;

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Aurora Audio', 'aurora.example', 'Aurora Audio | Sound you can see',
  'Headphones, speakers and studio gear, tuned by people who listen for a living.', 'mix:#0f1b30,#ffffff,#ff3590',
  'Aurora Audio began in a small Kampala workshop with one pair of hand-tuned headphones.\nToday every product is tested by ear before it ships.\n# Delivery\nWe deliver across Uganda in 1-3 days.',
  'Sound that *turns heads.*', '+256 700 000 000', '256700000000', 'hello@aurora.example', 'Kampala, Uganda', 'Mon-Sat 9:00am-6:00pm', 'UGX', 'Orbit 3D',
  '2020', 'NEW DROP', '', '', 'Made to be *heard.*', 'Ready when *you are.*',
  'Tell us which one you want and we will reply the same day.', 1, 0,
  'None', '', 0, 0, 0);
SET @h = LAST_INSERT_ID();
INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@h, 'highlight', 'Headphones', '', '', '', '', 0),
(@h, 'highlight', 'Speakers', '', '', '', '', 1),
(@h, 'highlight', 'Studio', '', '', '', '', 2),
(@h, 'highlight', 'Accessories', '', '', '', '', 3),
(@h, 'feature', 'Tested by ear', 'Every unit is checked before shipping', '', '', '', 4),
(@h, 'feature', 'Fast delivery', '1-3 days across Uganda', '', '', '', 5),
(@h, 'feature', '1 year warranty', 'We stand behind our work', '', '', '', 6),
(@h, 'collection', 'Listen', 'Headphones and earbuds', '', '', '', 7),
(@h, 'collection', 'Play', 'Speakers and soundbars', '', '', '', 8),
(@h, 'collection', 'Create', 'Microphones and decks', '', '', '', 9);
INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@h, 'Halo Headphones', 'Headphones', 1200000, 'Best seller', '', 0),
(@h, 'Pulse Speaker', 'Speakers', 850000, '', '', 1),
(@h, 'Nova Earbuds', 'Earbuds', 420000, 'New', '', 2),
(@h, 'Echo Soundbar', 'Speakers', 1500000, '', '', 3),
(@h, 'Drift Turntable', 'Decks', 2100000, '', '', 4),
(@h, 'Wave Microphone', 'Studio', 680000, '', '', 5);

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Rally Studio', 'rally.example', 'Rally Studio | Brands that move',
  'A design and motion studio for bold brands and websites people remember.', 'mix:#111111,#f3eee3,#d85416',
  'Rally started with three designers and one very loud idea: brands should move.\nWe build identities, websites and campaigns that people stop scrolling for.\n# How we work\nWe agree the brief, show you something real in a week and refine together.',
  'We make brands *move.*', '+256 700 000 000', '256700000000', 'hello@rally.example', 'Kampala, Uganda', 'Mon-Sat 9:00am-6:00pm', 'UGX', 'Kinetic',
  '2017', 'NOW BOOKING', '', '', 'Our *work.*', 'Let''s make something *loud.*',
  'Tell us about your project, your timeline and your budget.', 1, 0,
  'None', '', 0, 0, 0);
SET @h = LAST_INSERT_ID();
INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@h, 'highlight', 'Branding', '', '', '', '', 0),
(@h, 'highlight', 'Websites', '', '', '', '', 1),
(@h, 'highlight', 'Motion', '', '', '', '', 2),
(@h, 'highlight', 'Campaigns', '', '', '', '', 3),
(@h, 'feature', '120', 'Projects shipped', '', '', '', 4),
(@h, 'feature', '14', 'Awards won', '', '', '', 5),
(@h, 'feature', '9', 'Years making noise', '', '', '', 6),
(@h, 'feature', '98%', 'Clients who come back', '', '', '', 7),
(@h, 'lookbook', 'Fresh Fruit rebrand', 'Identity and packaging', '', '', '', 8),
(@h, 'lookbook', 'Kijani app launch', 'Motion and UI', '', '', '', 9),
(@h, 'lookbook', 'Nile Bank campaign', 'Film and social', '', '', '', 10),
(@h, 'lookbook', 'Savanna Tours site', 'Website', '', '', '', 11);
INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@h, 'Brand sprint', 'Branding', 6000000, '', '', 0),
(@h, 'Website build', 'Websites', 9500000, 'Popular', '', 1),
(@h, 'Motion pack', 'Motion', 3500000, '', '', 2);

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Prism Wealth', 'prism.example', 'Prism Wealth | Clear money, calmly managed',
  'Savings, planning and advice presented with total clarity.', 'mix:#0b0f1f,#eef2ff,#6c8cff',
  'Prism Wealth helps families and small businesses plan, save and grow with confidence.\nNo jargon, no hidden fees, just a clear plan and a real person to talk to.\n# Our promise\nIf we cannot explain it simply, we will not sell it.',
  'Clear, calm and *beautifully simple.*', '+256 700 000 000', '256700000000', 'hello@prism.example', 'Kampala, Uganda', 'Mon-Sat 9:00am-6:00pm', 'UGX', 'Glass',
  '2021', 'OPEN FOR CLIENTS', '', '', 'Built on *trust.*', 'Start in *minutes.*',
  'Message us and we will set everything up with you.', 1, 0,
  'None', '', 0, 0, 0);
SET @h = LAST_INSERT_ID();
INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@h, 'highlight', 'Savings', '', '', '', '', 0),
(@h, 'highlight', 'Planning', '', '', '', '', 1),
(@h, 'highlight', 'Insurance', '', '', '', '', 2),
(@h, 'highlight', 'Investments', '', '', '', '', 3),
(@h, 'feature', 'Secure', 'Your data stays protected', '', '', '', 4),
(@h, 'feature', 'Simple', 'One clear monthly price', '', '', '', 5),
(@h, 'feature', 'Human', 'Real people on every reply', '', '', '', 6),
(@h, 'collection', 'Plan', 'Goals, budgets and cover', '', '', '', 7),
(@h, 'collection', 'Build', 'Savings and investments', '', '', '', 8),
(@h, 'collection', 'Grow', 'Reviews and advice', '', '', '', 9);
INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@h, 'Starter plan', 'Plan', 50000, '', '', 0),
(@h, 'Growth plan', 'Build', 150000, 'Popular', '', 1),
(@h, 'Premium plan', 'Grow', 400000, '', '', 2);

