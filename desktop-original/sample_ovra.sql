-- WebStudio sample: OVRA Activewear, a fashion shop like the one in the video.
-- Hero effect: Particle Portrait. Product display: Rail. Template: Shop.
-- Run install_ovra_sample.bat (it fills in the picture folder for you), then open WebStudio.
USE webstudio;

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes, shop_display)
VALUES ('OVRA', 'ovra.example', 'OVRA | Gear up every season',
  'Performance wear for every workout. Jackets, hoodies and bags, ordered on WhatsApp.', 'Purple',
  'OVRA makes clothes that move with you.\nLight shells for rainy runs, warm fleeces for cold mornings and bags that carry the whole week.\n# Our promise\nHonest fabrics, clean cuts and free swaps within 30 days.',
  'Gear up every season', '+256 700 000 000', '256700000000', 'hello@ovra.example', 'Kampala, Uganda', 'Mon-Sat 9:00am-7:00pm', 'UGX', 'Shop',
  '2024', 'ACTIVEWEAR', '__DIR__/sample_images/ovra/hero.png', '__DIR__/sample_images/ovra/plum_zip.png', 'Made to *move.*', 'Every season, *every workout.*',
  'Pick a piece, tap it, and order on WhatsApp in seconds.', 1, 0,
  'Particle Portrait', '', 0, 1, 0, 'Rail');
SET @s = LAST_INSERT_ID();

INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@s, 'Trail Shell', 'Jackets', 380000, 'New', '__DIR__/sample_images/ovra/trail_shell.png', 0),
(@s, 'Summit Puffer', 'Jackets', 520000, 'Limited', '__DIR__/sample_images/ovra/summit_puffer.png', 1),
(@s, 'Alpine Fleece', 'Hoodies', 290000, '', '__DIR__/sample_images/ovra/alpine_fleece.png', 2),
(@s, 'Stone Hoodie', 'Hoodies', 240000, '', '__DIR__/sample_images/ovra/stone_hoodie.png', 3),
(@s, 'Night Jacket', 'Jackets', 450000, '', '__DIR__/sample_images/ovra/night_jacket.png', 4),
(@s, 'Plum Zip', 'Hoodies', 310000, 'New', '__DIR__/sample_images/ovra/plum_zip.png', 5),
(@s, 'Weekend Duffel', 'Bags', 280000, '', '__DIR__/sample_images/ovra/weekend_duffel.png', 6),
(@s, 'Field Pack', 'Bags', 220000, '', '__DIR__/sample_images/ovra/field_pack.png', 7);

INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@s, 'collection', 'Jackets', 'Shells and puffers for rain, wind and cold.', '__DIR__/sample_images/ovra/trail_shell.png', '', 0),
(@s, 'collection', 'Hoodies', 'Soft fleece layers for the gym and the street.', '__DIR__/sample_images/ovra/alpine_fleece.png', '', 1),
(@s, 'collection', 'Bags', 'Duffels and packs that carry the whole week.', '__DIR__/sample_images/ovra/weekend_duffel.png', '', 2),
(@s, 'feature', 'Free', 'Delivery in Kampala', '', '', 0),
(@s, 'feature', '30', 'Day free swaps', '', '', 1),
(@s, 'feature', '100%', 'Honest fabrics', '', '', 2),
(@s, 'feature', '24h', 'WhatsApp replies', '', '', 3),
(@s, 'lookbook', 'Trail Shell', 'Autumn', '__DIR__/sample_images/ovra/trail_shell.png', '', 0),
(@s, 'lookbook', 'Plum Zip', 'Studio', '__DIR__/sample_images/ovra/plum_zip.png', '', 1),
(@s, 'lookbook', 'Night Jacket', 'City', '__DIR__/sample_images/ovra/night_jacket.png', '', 2),
(@s, 'lookbook', 'Field Pack', 'Weekend', '__DIR__/sample_images/ovra/field_pack.png', '', 3),
(@s, 'highlight', 'Gear up every season', '', '', '', 0),
(@s, 'highlight', 'Every workout', '', '', '', 1),
(@s, 'highlight', 'Made to move', '', '', '', 2),
(@s, 'perk', 'Order on WhatsApp in seconds', '', '', '', 0),
(@s, 'perk', 'Free delivery in Kampala', '', '', '', 1),
(@s, 'social', 'Instagram', '', '', 'instagram.com', 0),
(@s, 'social', 'WhatsApp', '', '', 'wa.me/256700000000', 1);
