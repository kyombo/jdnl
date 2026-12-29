WEB STUDIO - Visual Studio 2013 (VB.NET WinForms) + MySQL 5.5
=============================================================

1. DATABASE
   Double-click install_database.bat   (or in the mysql client: source C:/path/schema.sql)
   Default app login: admin / admin123

2. VISUAL STUDIO
   - Install MySQL Connector/NET 6.9.x first.
   - Open WebStudio.sln
   - If MySql.Data shows a yellow warning under References:
     remove it and re-add it (Add Reference > Assemblies > Extensions > MySql.Data).
   - Press F5.

3. FIRST RUN
   On the login screen click Settings and enter your MySQL server, port,
   user and password. Click Test, then Save. Settings are stored in
   settings.ini next to the .exe.

FORMS
   LoginForm       - login screen (uses the users table)
   MainForm        - list of websites: New, Edit, Delete, Pages, Generate, Preview
   SiteEditorForm  - add/edit a website (name, domain, title, theme, content)
   PagesForm       - extra pages for a website (About, Contact, ...)
   SettingsForm    - MySQL connection settings with Test button

SHOP TEMPLATE (builds sites like D'S Closet)
   1. Edit a site > Template = Shop. Fill the 3 tabs:
        General            name, tagline, description, theme, story text
        Contact and Shop   phone, WhatsApp, email, location, hours, currency
        Look and Sections  est. year, brand line, hero image, story image, titles
   2. Products button  - name, category, price, badge (New/Bestseller/Limited), image
   3. Sections button  - Collections, Story features, Lookbook, Scrolling highlights,
                         Social links, WhatsApp perks
   4. Generate / Preview. The page gets: hero, scrolling highlights, collections,
      shop with category filter + Order via WhatsApp, story, lookbook, newsletter,
      contact, auto price guide table and footer.
   The newsletter box opens the visitor's email program (a static site cannot store emails).
   Example data: run install_sample.bat (loads the full D'S Closet site).
   Existing databases are upgraded automatically when the app starts.

TEMPLATES AND THEMES   (Edit a site > General tab)
   Templates:
     Simple       text pages (Pages button).
     Shop         one-page online store with Order via WhatsApp.
     Restaurant   one-page menu (products shown as menu rows), specials, gallery, order / reserve box.
     Portfolio    services, packages and rates, selected work gallery, "Hire me" call to action.
     Business     services, packages and pricing, recent projects, "Get a quote" call to action.
     Shop, Restaurant, Portfolio and Business all use the Products and Sections buttons:
       Products             menu items / packages / rates (name, category, price, badge, picture)
       Collections          category or service cards  (Link = product category to open)
       Lookbook             gallery / selected work / projects
       Story features, Scrolling highlights, Social links, WhatsApp perks work in all of them.
   Themes (work in every template): Blue, Green, Orange, Dark, Elegant, Rose, Purple, Teal, Red,
     Navy, Ocean, Gold, Forest, Coffee, Sunset, Midnight, Charcoal.

3D MOTION (Shop, Restaurant, Portfolio, Business) - Edit a site > "3D Motion" tab
   Hero effect:
     Mouse Tilt        hero text and picture move in 3D with the mouse.
     Scroll Rotate     the hero picture turns and zooms in 3D while the visitor scrolls.
     Scroll Sequence   a video (mp4/webm) or a folder of numbered pictures plays forward as the
                       visitor scrolls - the "liquid metal turns into a car" style of hero.
                       Frames: frame001.jpg, frame002.jpg ... (long sequences are thinned to ~400).
                       Tip: for smooth video scrubbing export the video with a keyframe on every
                       frame, or use a frames folder. Without media it falls back to Mouse Tilt.
   Options:
     3D tilt cards     products, collections and lookbook cards tilt toward the mouse with a glare.
     3D reveal         sections swing into view while scrolling.
     Floating shapes   spinning 3D cubes in the hero.
   Visitors with "reduce motion" turned on get a calm static version. All options are off by default.

CINEMATIC SCROLL SCENES (Scroll Sequence hero)
   Edit a site > 3D Motion > Hero effect = Scroll Sequence, then Sections > "Scroll scenes (cinematic hero)".
   Add one item per scene:
     Title    big words that zoom and fade in over the scene (leave short, e.g. VELA ARMON)
     Details  small line under the title
     Image    a video (mp4/webm/mov), a folder of numbered pictures, or one still picture
     Order    scene order (0, 1, 2 ...)
   Scenes crossfade as the visitor scrolls, the scrolling is eased so it feels smooth, the hero
   tilts slightly with the mouse, and dots on the right jump to any scene.
   SMOOTH VIDEO: put ffmpeg.exe in the same folder as WebStudio.exe (or on PATH). Videos are then
   converted to pictures automatically (about 240 per scene), which scrub far smoother than a video.
   Without ffmpeg the video itself is scrubbed, so export it with a keyframe on every frame.
   With no scenes added, the single "Scroll media" on the 3D Motion tab still works as one scene.
   Existing databases get the new columns automatically when the app starts.

ALL THE COLOURS
   The Theme box now lists 17 original themes plus about 50 colours (Crimson, Coral, Emerald, Sky Blue,
   Lavender, Brown, Silver, Black, White ...), each with a colour swatch. Choose "Custom..." at the end
   to open the Windows colour picker and use ANY colour. The header and page tints are worked out for you.

HOST FREE (button on the main screen)
   Select a site and click Host Free. The site is generated, zipped and uploaded to Netlify, which gives
   it a free address like  yourname.netlify.app  (HTTPS included, no payment).
   First time: click "Get token (free)", create a free Netlify account, make a New access token, paste it.
   The token is saved in settings.ini next to the .exe (keep that file private).
   Click Host Free again after changes to update the same address. "New address" starts a fresh one.
   No token? Use "Open site folder" + Netlify Drop (drag the folder), or GitHub Pages / Cloudflare Pages.
   A custom .com / .ug name is never free; buy one at any registrar and connect it in Netlify later.

PRODUCT CATEGORY
   The Category box on the Products screen is free text - type any category you like.
   The shop's filter buttons are built from the categories you type.

Generated sites go to: Documents\WebStudioSites\<site name>\
In content boxes: start a line with "# " for a heading, other lines become paragraphs.

CINEMATIC SAMPLES
   Run install_cinematic_samples.bat (after install_database.bat and opening the app once).
   Loads two sample sites: Vela Armon (Business) and Iron Stag Motors (Shop), both with scroll scenes.
   Add your own video or picture folder to each scene: Sections > Scroll scenes > Edit.

INTERFACE AND LOGIN (new)
   Login: modern split screen, remember username, show password, Caps Lock warning, live database
   status, and a 30 second lock after 5 wrong attempts.
   Main screen: sidebar menu (Site / Content / Publish), summary cards, live search box, right-click menu
   on the list, Change Password and Log Out. Every other window uses the same colours and flat buttons.

DIALOG BANNERS
   Every dialog (Edit Website, Products, Sections, Pages, Host Free, Settings, Change Password) has
   a title banner with a short description, a cleaner font and the same colours as the main screen.
   The app opens straight on the login screen (the splash screen was removed).

LIGHT COLOUR = APP COLOUR (new)
   The light colour you pick on the lamp login screen becomes the colour of the whole app after you sign in:
   buttons, logo, avatar, sidebar tints, selected rows and focus borders. It is remembered in settings.ini
   (lightcolor=) so the lamp starts on your colour next time. Very light colours (white) get dark button text.

MEMBER LOGINS
   Select a site > Members / Logins. Add usernames, passwords (8+ characters) and roles, then add private pages
   and choose who sees each one. Generate or Host Free again after every change.
   Private text is encrypted, but a static site cannot block password guessing, change passwords online or
   record who signed in. Do not put medical records, exam results or other sensitive personal data there.


PREMIUM CINEMATIC PAGE (new)
   Every generated site now opens with: a loading screen with real progress, a full-screen scroll film drawn on a
   canvas (frames are blended for extra smoothness and kept sharp on retina / 4K screens), titles that rise word by
   word, slight 3D tilt and parallax with the mouse, film grain, glow cursor, scene counter, progress bar, clickable
   scene dots, a scrolling title strip, then About / Offer / Contact sections that reveal as you scroll, with
   3D-tilting cards and magnetic buttons. Phones get the same page without the mouse effects.
   Sharper frames: with ffmpeg.exe next to WebStudio.exe, each scene video becomes 1920 px WebP pictures
   (24 per second, thinned to 240 per scene). Use the best video you can: 1080p or 4K, 5 to 10 seconds per scene.
   Tip for the "liquid metal turns into a car" look: make each scene video from a start picture and an end picture
   with an AI video tool (Kling, Runway, Veo, Luma), then add it as a Scroll scene. Avoid videos that start on black.


REAL ESTATE TEMPLATE (new)
   Edit a site > Template = Real Estate (theme Gold is picked for you). It builds a luxury property page like the
   "step inside a website" videos: full-screen scroll film, huge titles, key facts, residences list, gallery, private viewing form.
   Where each part comes from:
     Scroll scenes (Sections)  the film. Title = big words, Details = small line, Image = video / frames folder / picture.
                               Put *stars* around words to show them in italic serif + accent colour: THE CITY, *in silence.*
     Intro heading + text      the big statement under the film (General tab, stars work here too).
     Story features            key facts that count up. Title = number (48, 3,008, 24/7), Details = label (Floors).
     Story heading + text      the cream About section; Story image = picture on the right (Look and Sections tab).
     Lookbook                  the gallery that slides sideways while you scroll.
     Products                  the residences list. Name, Category = beds / size, Price, Badge, Image = picture shown on hover.
     Collections               the Life here rows (Title, Details, Image).
     Scrolling highlights      the moving title strip.   Social links: footer buttons.
     Phone / WhatsApp / Email  the Private viewing form sends the request to WhatsApp (or email if no WhatsApp number).
   Example: run install_realestate_sample.bat (loads Solene Residences). Then generate and add your own video or pictures.


MIX COLOURS (new)
   Edit a site > Theme box > "Mix colours..." (second to last item). A mixer opens with three colours:
     Background   the page colour (cream, navy, charcoal ...)
     Text         the colour of headlines and body text
     Accent       buttons, prices, highlights (burnt orange, hot pink, electric blue ...)
   Type a hex code like #d4541e or click Pick... to use the Windows colour picker. The live preview shows the
   header, headline, button and card in your colours. Presets: Cream + Orange, Navy + Pink, Charcoal + Blue,
   Black + Gold, White + Teal, Sand + Forest.
   The mixer starts from the theme you had selected, so you can pick Gold or Navy first and then change one colour.
   Works in every template. In Real Estate and the cinematic pages the darker of Background / Text becomes the
   page and the lighter one becomes the text and the cream sections, so Cream + Black gives a black page with cream text.
   If text and background are too close, the text is switched to black or white automatically so it stays readable.
   The mix is saved with the site (existing databases widen the theme column automatically when the app starts).

LAMP LOGIN (new)
   The login screen is now a dark room with a desk lamp. Pull the gold cord (click it, or drag it down) to turn the
   light on: the lamp glows, the room lights up with a short flicker and a click, and the sign-in card slides in.
   Pull again to turn it off. If the light is off, Enter or Space also turns it on.
   LIGHT COLOUR dots under the lamp: amber, cyan, green, white, pink, and + to mix any colour with the Windows
   colour picker. The card border, button, focus rings and links follow the light colour.
   Remember me, Show password, Caps Lock warning, the 30 second lock after 5 wrong tries, the database status and
   Database settings all work as before. Drag the empty background to move the window.

PREVIEW INSIDE THE APP
   Preview (button or right-click menu) opens a window inside Web Studio with Desktop / Tablet / Phone widths,
   Refresh (generates the site again) and Open in browser.
   It uses the Microsoft Edge engine, so it looks exactly like the page in a browser (scroll film, 3D, canvas).
   The first time you click Preview, Web Studio asks to download the engine (about 15 MB, one time, needs internet)
   and, if this PC lacks the free Edge WebView2 Runtime, to install it. No .bat file is needed any more
   (get_webview2.bat still works as a manual way). If you say No, a basic old-engine preview is used instead.

EXTRA PAGES IN EVERY TEMPLATE (new)
   The Pages button now works for all templates (Shop, Restaurant, Portfolio, Business, Real Estate ...).
   Each page you add (name, file name, text, order) becomes its own page, e.g. about.html, in the same dark style
   with the same colours, and a link to it is added to the menu of the home page and of every other page.
   In the text box start a line with "# " for a heading; other lines are paragraphs. Generate / Host Free again after changes.

ORDERS PAGE - BUY ON CLICK (new)
   Every product that has a price (Products button) is automatically orderable. The generated site gets:
     - an "Order now" button on each product card, which opens orders.html with that product already added,
     - an Order link in the menu of every page,
     - orders.html: every product with price and a - / + quantity picker, a live summary and total, and fields for
       the customer's name, phone and note or delivery address.
   "Order on WhatsApp" sends the full order (items, quantities, prices, total, customer details) to the WhatsApp number
   of the site; "Order by email" does the same by email. With neither set, a Copy order button is shown.
   Set the WhatsApp number, email and currency on Edit a site > Contact and Shop. The cart is remembered in the visitor's browser.
   NOTE: a static website cannot take card or mobile-money payments or store orders. The shop receives each order as a
   WhatsApp/email message and confirms payment itself. Products with price 0 are shown but cannot be ordered.

MEDIA LIBRARY (new)
   Every picture, video or frames folder you choose is copied into Documents\WebStudioMedia and the website uses that
   copy. Web Studio never deletes files from this folder, so your sites keep their images even if you later move or
   delete the originals, and even if you delete a product or a website. Pictures added in older versions are copied in
   automatically the next time the app starts, you generate, or you close an editing window. Click "Media Folder" on
   the main screen to open it. Back this folder up together with the database.

PRODUCT DISPLAY (Rail / Shelf)
Edit site > 3D Motion tab > Product display. Works with Shop, Restaurant, Portfolio, Business.
  Grid  - normal product cards (default).
  Rail  - pieces hang on a clothes rail; drag it sideways or use the arrows.
  Shelf - products sit in cubby holes; hover lifts the item.
Rail and Shelf open a detail card on click with the price and the WhatsApp/email order button.
The database column shop_display is added automatically when the app starts.

PARTICLE PORTRAIT HERO
Edit site > 3D Motion tab > Hero effect > Particle Portrait.
Uses the Hero image (Edit site > Hero image). The generator turns it into a cloud of coloured dots
(about 7,000) on a dark background; the dots part around the mouse or finger and spring back.
Best with a person or product on a plain, even background. The picture itself is not shown on the page.
If the image cannot be read the site falls back to a normal hero. Visitors with 'reduce motion' see a still portrait.

OVRA SAMPLE SITE (like the fashion site in the video)
1) Run install_database.bat once, and open WebStudio once so it upgrades the database.
2) Double-click install_ovra_sample.bat and type your MySQL password.
3) Open WebStudio, select OVRA in the list and click Preview.
It uses the Shop template, the Particle Portrait hero, the Rail product display and 8 products.
The pictures are in the sample_images\ovra folder (keep that folder next to the .bat file).


EDITORIAL TEMPLATE (new)
   Edit a site > Template = Editorial (the colours Cream + Black + Burnt Orange are picked for you; change them any time
   with Theme > Mix colours...). It builds a clean, modern one-page site like a startup or agency website: a rounded
   sticky menu, a big serif headline with one italic accent word, a picture with a floating info card, a moving word strip,
   about + features, collections, offer cards with an Order now button, a gallery and a big call-to-action band.
   Where each part comes from:
      Tagline                   the big headline. Put *stars* round words to show them italic in the accent colour:
                                Work that moves your business *forward.*   (no stars = the last two words are italic)
      Description               the short paragraph under the headline.
      Brand line / Est. year    the small pill above the headline.
      Hero image                the picture beside the headline (without one you get a soft gradient in your colours).
      Story heading + text      the About section (stars work in the heading); Story features = the cards beside it.
      Intro heading + text      the big call-to-action band near the bottom (stars work here too).
      Products                  the floating card shows the first three; the Offer section shows all, each with Order now
                                (WhatsApp, or email when there is no WhatsApp number).
      Collections / Lookbook    the Explore cards and the Gallery.   Scrolling highlights = the moving word strip.
      Social links, phone, WhatsApp, email, location, hours  the Contact section and the header button.
      Pages button              extra pages are linked in the header menu, as in every template.
   Colours: the page uses your Background, Text and Accent colours directly, so Cream + Black + Orange gives a light page,
   and Navy + White + Pink gives a dark one. Example: run install_editorial_sample.bat (loads Halden Ops).


PREMIUM MOTION TEMPLATES (new): Orbit 3D, Kinetic, Glass
   Edit a site > Template. Each one picks matching mixed colours for you; change them with Theme > Mix colours...
   All three read the same fields as the Editorial template (tagline with *stars* for italic words, description, brand line,
   hero image, story, products, features, collections, lookbook, highlights, contact, social links, Pages button).
   They also respect "reduce motion" settings and work on phones.

   ORBIT 3D     A rotating 3D ring of cards beside the headline. Drag it with the mouse or finger, scroll to spin it, move
                the mouse to tilt it. It shows your Products (then Lookbook, Collections, Features) with their pictures and
                a soft reflection and floor shadow. A spinning "drag to spin" badge, tilt-on-hover cards below.
   KINETIC      Giant uppercase headline whose words slide up, a glowing spinning orb (your hero image sits inside it),
                two marquee rows that skew as you scroll, a cursor follower, magnetic buttons, counting numbers (give a
                Story feature a number as its title, e.g. 120 / Projects shipped) and a gallery that slides sideways while
                you scroll down (from Lookbook, else Products, else Collections).
   GLASS        Soft moving colour glow with film grain, a rotating glass cube (its six faces come from your features),
                glass cards with a light glare that follows the mouse, and your hero image in a glass frame.
   Realistic look: add real photos (Hero image, product pictures, lookbook) or press Make Images; the ring, gallery and
   cards use them with depth, reflections and shadows. Without pictures you get gradient cards in your colours.
   Examples: run install_showcase_samples.bat (loads Aurora Audio, Rally Studio and Prism Wealth).
