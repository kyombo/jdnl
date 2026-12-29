CREATE DATABASE IF NOT EXISTS webstudio CHARACTER SET utf8;
USE webstudio;

CREATE TABLE IF NOT EXISTS users (
  id INT AUTO_INCREMENT PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  password_hash VARCHAR(64) NOT NULL
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS websites (
  id INT AUTO_INCREMENT PRIMARY KEY,
  site_name VARCHAR(100) NOT NULL,
  domain VARCHAR(150),
  page_title VARCHAR(200),
  description VARCHAR(255),
  theme VARCHAR(60) DEFAULT 'Blue',
  content TEXT,
  tagline VARCHAR(200),
  phone VARCHAR(50),
  whatsapp VARCHAR(50),
  email VARCHAR(100),
  location VARCHAR(150),
  hours VARCHAR(100),
  currency VARCHAR(10) DEFAULT 'UGX',
  template VARCHAR(20) DEFAULT 'Simple',
  est_year VARCHAR(10),
  brand_line VARCHAR(100),
  hero_image VARCHAR(500),
  story_image VARCHAR(500),
  story_heading VARCHAR(150),
  intro_heading VARCHAR(150),
  intro_text VARCHAR(500),
  newsletter TINYINT DEFAULT 1,
  price_guide TINYINT DEFAULT 1,
  motion_hero VARCHAR(20) DEFAULT 'None',
  motion_media VARCHAR(500),
  motion_tilt TINYINT DEFAULT 0,
  motion_reveal TINYINT DEFAULT 0,
  motion_shapes TINYINT DEFAULT 0,
  shop_display VARCHAR(10) DEFAULT 'Grid',
  created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS pages (
  id INT AUTO_INCREMENT PRIMARY KEY,
  website_id INT NOT NULL,
  page_name VARCHAR(100) NOT NULL,
  file_name VARCHAR(100),
  content TEXT,
  sort_order INT DEFAULT 0,
  FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS products (
  id INT AUTO_INCREMENT PRIMARY KEY,
  website_id INT NOT NULL,
  name VARCHAR(150) NOT NULL,
  category VARCHAR(80),
  price DECIMAL(14,0) DEFAULT 0,
  badge VARCHAR(20),
  image VARCHAR(500),
  sort_order INT DEFAULT 0,
  FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS site_items (
  id INT AUTO_INCREMENT PRIMARY KEY,
  website_id INT NOT NULL,
  kind VARCHAR(20) NOT NULL,
  title VARCHAR(150) NOT NULL,
  details VARCHAR(500),
  image VARCHAR(500),
  link VARCHAR(300),
  sort_order INT DEFAULT 0,
  FOREIGN KEY (website_id) REFERENCES websites(id) ON DELETE CASCADE
) ENGINE=InnoDB;

-- Default login: admin / admin123
INSERT IGNORE INTO users (username, password_hash) VALUES ('admin', SHA1('admin123'));
