-- WebStudio sample sites inspired by the two scroll-animation demo videos.
-- 1) Vela Armon  : luxury residences / watches / yachts / aviation (Business template, Scroll Sequence hero)
-- 2) Iron Stag Motors : "Arrive like you mean it" black G-class style car site (Shop template, Scroll Sequence hero)
-- Scene "Image" is left empty. In WebStudio: Sections > Scroll scenes > Edit, then pick your own video (mp4/webm)
-- or a folder of numbered pictures for each scene. Until then each scene shows a gradient still.
USE webstudio;

-- ============ 1. VELA ARMON ============
INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Vela Armon', 'velaarmon.com', 'Vela Armon | Residences, Horology, Yachts, Aviation',
  'A private collection of the finest residences, watches, yachts and aircraft.', 'Midnight',
  '# The art of arriving\nVela Armon curates the rare: skyline residences, mechanical masterpieces, ocean-going yachts and private aviation.\nEvery piece is chosen by hand and presented with complete discretion.',
  'Rise above the ordinary', '+256 700 000 000', '256700000000', 'concierge@velaarmon.com', 'Kampala, Uganda', 'By appointment', 'USD', 'Business',
  '2026', 'PRIVATE COLLECTION', '', '', 'Our promise', 'Four worlds. One standard.',
  'Scroll to move from the clouds to the runway.', 1, 0,
  'Scroll Sequence', '', 1, 1, 0);
SET @vela = LAST_INSERT_ID();

INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@vela, 'scene', 'VELA ARMON', 'Above the clouds, beyond the ordinary', '', '', 0),
(@vela, 'scene', 'Residences', 'Sky-high living with the horizon as your garden', '', '', 1),
(@vela, 'scene', 'Horology', 'Mechanical movements built to outlive us', '', '', 2),
(@vela, 'scene', 'Yachts', 'The sea, on your own terms', '', '', 3),
(@vela, 'scene', 'Aviation', 'Wheels up when you are ready', '', '', 4),
(@vela, 'collection', 'Residences', 'Penthouses and skyline towers', '', 'Residences', 0),
(@vela, 'collection', 'Horology', 'Rare and limited timepieces', '', 'Horology', 1),
(@vela, 'collection', 'Yachts', 'Superyachts and charters', '', 'Yachts', 2),
(@vela, 'collection', 'Aviation', 'Private jets and helicopters', '', 'Aviation', 3),
(@vela, 'feature', 'Discreet', 'Private viewings only', '', '', 0),
(@vela, 'feature', 'Verified', 'Every item authenticated', '', '', 1),
(@vela, 'highlight', 'Skyline Penthouses', '', '', '', 0),
(@vela, 'highlight', 'Limited Calibres', '', '', '', 1),
(@vela, 'highlight', 'Ocean Charters', '', '', '', 2),
(@vela, 'highlight', 'Private Jets', '', '', '', 3),
(@vela, 'perk', 'Private concierge on WhatsApp', '', '', '', 0),
(@vela, 'perk', 'Worldwide delivery and handover', '', '', '', 1),
(@vela, 'social', 'Instagram', '', '', 'https://instagram.com/', 0);

INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@vela, 'Sky Penthouse, 42nd floor', 'Residences', 4800000, 'Limited', '', 0),
(@vela, 'Garden Villa, waterfront', 'Residences', 2900000, 'New', '', 1),
(@vela, 'Skeleton Tourbillon', 'Horology', 185000, 'Limited', '', 2),
(@vela, 'Perpetual Calendar Gold', 'Horology', 96000, 'Bestseller', '', 3),
(@vela, '38 m Motor Yacht', 'Yachts', 6200000, 'New', '', 4),
(@vela, 'Week Charter, Mediterranean', 'Yachts', 120000, '', '', 5),
(@vela, 'Light Jet, 8 seats', 'Aviation', 7400000, 'Limited', '', 6),
(@vela, 'Executive Helicopter', 'Aviation', 3100000, '', '', 7);

-- ============ 2. IRON STAG MOTORS ============
INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Iron Stag Motors', 'ironstagmotors.com', 'Iron Stag Motors | Arrive like you mean it',
  'Hand-finished black luxury off-roaders and SUVs.', 'Black',
  '# Built to be noticed\nLiquid metal becomes machine. Iron Stag Motors imports, detail and customises premium SUVs in matte and gloss black.\nEvery vehicle is inspected, protected and delivered ready to turn heads.',
  'Arrive like you mean it', '+256 700 000 001', '256700000001', 'sales@ironstagmotors.com', 'Kampala, Uganda', 'Mon-Sat 9am-6pm', 'USD', 'Shop',
  '2026', 'LUXURY SUVs', '', '', 'The build', 'Pick your presence', 'Scroll and watch the metal take shape.', 1, 1,
  'Scroll Sequence', '', 1, 1, 0);
SET @stag = LAST_INSERT_ID();

INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@stag, 'scene', 'ARRIVE LIKE YOU MEAN IT', 'Liquid metal, pouring into form', '', '', 0),
(@stag, 'scene', 'FORGED', 'Panel by panel, the machine takes shape', '', '', 1),
(@stag, 'scene', 'ASSEMBLED', 'Engine, frame and finish', '', '', 2),
(@stag, 'scene', 'READY', 'Black on black. Built to command the road', '', '', 3),
(@stag, 'collection', 'Off-Road', 'Boxy, rugged and capable', '', 'Off-Road', 0),
(@stag, 'collection', 'Luxury SUV', 'Leather, tech and presence', '', 'Luxury SUV', 1),
(@stag, 'collection', 'Detailing', 'Ceramic coating and wraps', '', 'Detailing', 2),
(@stag, 'feature', 'Inspected', '150-point check on every vehicle', '', '', 0),
(@stag, 'feature', 'Protected', 'Ceramic coating included', '', '', 1),
(@stag, 'highlight', 'Matte Black Finish', '', '', '', 0),
(@stag, 'highlight', 'Red Leather Interiors', '', '', '', 1),
(@stag, 'highlight', 'Delivery Nationwide', '', '', '', 2),
(@stag, 'perk', 'Free test drive on request', '', '', '', 0),
(@stag, 'perk', 'WhatsApp us a model and get a quote today', '', '', '', 1);

INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@stag, 'G-Class Black Edition', 'Off-Road', 185000, 'Bestseller', '', 0),
(@stag, 'G-Class Convertible', 'Off-Road', 210000, 'Limited', '', 1),
(@stag, 'Range Executive', 'Luxury SUV', 120000, 'New', '', 2),
(@stag, 'Full Matte Wrap', 'Detailing', 3500, '', '', 3),
(@stag, 'Ceramic Coating Pro', 'Detailing', 1800, 'Bestseller', '', 4);
