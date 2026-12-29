-- WebStudio sample: luxury real estate site (Real Estate template), inspired by the "step inside a website" scroll video.
-- Scene / gallery / residence images are left empty. In WebStudio:
--   Sections > Scroll scenes > Edit  -> pick a video (mp4/webm) or a folder of numbered pictures for each scene
--   Sections > Lookbook              -> gallery pictures
--   Products                         -> residences (the picture shows when the visitor hovers a row)
USE webstudio;

INSERT INTO websites (site_name, domain, page_title, description, theme, content, tagline, phone, whatsapp, email, location, hours, currency, template,
  est_year, brand_line, hero_image, story_image, story_heading, intro_heading, intro_text, newsletter, price_guide,
  motion_hero, motion_media, motion_tilt, motion_reveal, motion_shapes)
VALUES ('Solene Residences', 'solene.example', 'Solene Residences | Private homes above the city',
  'Eighty-eight private residences with skyline views. Book a private viewing.', 'Gold',
  'Solene rises forty-eight floors above the city, yet inside it is quiet.\nEvery home has a sheltered terrace, floor-to-ceiling glass and a kitchen made for people who cook.\n# Details\nCompletion in 2028. Secure parking, 24-hour concierge, private cinema, spa and rooftop pool.',
  'Above the city, within it.', '+256 700 000 000', '256700000000', 'viewings@solene.example', 'Kampala, Uganda', 'By appointment, daily 9:00am-6:00pm', 'USD', 'Real Estate',
  '2026', 'PRIVATE RESIDENCES', '', '', 'The *threshold.*', 'Above the city, *within it.*',
  'Eighty-eight homes. One quiet address.', 1, 0,
  'Scroll Sequence', '', 0, 0, 0);
SET @s = LAST_INSERT_ID();

INSERT INTO site_items (website_id, kind, title, details, image, link, sort_order) VALUES
(@s, 'scene', 'Above the *city.*', 'Private residences with skyline views.', '', '', 0),
(@s, 'scene', 'The city, *in silence.*', 'Quiet, sheltered homes high above the street.', '', '', 1),
(@s, 'scene', 'Room, *outdoors.*', 'Every living room opens onto its own terrace.', '', '', 2),
(@s, 'scene', 'See it, *in person.*', 'Private viewings by appointment.', '', '', 3),
(@s, 'feature', '48', 'Floors', '', '', 0),
(@s, 'feature', '88', 'Residences', '', '', 1),
(@s, 'feature', '3,008', 'Sq ft largest', '', '', 2),
(@s, 'feature', '615', 'Feet high', '', '', 3),
(@s, 'collection', 'The Terrace', 'A sheltered outdoor room for every home, facing the city.', '', '', 0),
(@s, 'collection', 'The Kitchen', 'Walnut, stone and warm light, made for hosting.', '', '', 1),
(@s, 'collection', 'The Skyline', 'Floor-to-ceiling glass from living room to bedroom.', '', '', 2),
(@s, 'lookbook', 'The Terrace', 'Level 12', '', '', 0),
(@s, 'lookbook', 'The Kitchen', 'Residence 04', '', '', 1),
(@s, 'lookbook', 'The Lobby', 'Ground floor', '', '', 2),
(@s, 'lookbook', 'The Rooftop Pool', 'Level 48', '', '', 3),
(@s, 'highlight', 'Skyline living', '', '', '', 0),
(@s, 'highlight', 'Private terraces', '', '', '', 1),
(@s, 'highlight', 'Quiet by design', '', '', '', 2),
(@s, 'social', 'Instagram', '', '', 'instagram.com', 0);

INSERT INTO products (website_id, name, category, price, badge, image, sort_order) VALUES
(@s, 'Loggia Residence', '2 bed, 120 sqm, terrace', 650000, 'New', '', 0),
(@s, 'Corner Residence', '3 bed, 180 sqm, wraparound glass', 980000, '', '', 1),
(@s, 'Sky Residence', '3 bed, 240 sqm, double-height living room', 1450000, 'Limited', '', 2),
(@s, 'Penthouse', '4 bed, 320 sqm, private pool', 3200000, '', '', 3);
