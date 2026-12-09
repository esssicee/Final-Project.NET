-- ============================================================
-- ETF SIMULATOR - Smart ETF Learning
-- MySQL / MariaDB Database Schema (`etf_investment_simulator`)
-- ============================================================

CREATE DATABASE IF NOT EXISTS `etf_investment_simulator`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_general_ci;

USE `etf_investment_simulator`;

CREATE TABLE IF NOT EXISTS `users` (
  `user_id` int(11) NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) NOT NULL,
  `username` varchar(50) NOT NULL,
  `email` varchar(120) DEFAULT NULL,
  `password_hash` varchar(255) NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `etfs` (
  `etf_id` int(11) NOT NULL AUTO_INCREMENT,
  `ticker` varchar(20) NOT NULL,
  `etf_name` varchar(100) NOT NULL,
  `description` varchar(255) DEFAULT NULL,
  `provider` varchar(100) DEFAULT NULL,
  `current_price` decimal(18,2) NOT NULL,
  `annual_return` decimal(8,4) NOT NULL,
  `expense_ratio` decimal(8,4) DEFAULT 0.0000,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`etf_id`),
  UNIQUE KEY `ticker` (`ticker`),
  CONSTRAINT `chk_etf_price` CHECK (`current_price` > 0),
  CONSTRAINT `chk_etf_return` CHECK (`annual_return` > -100),
  CONSTRAINT `chk_etf_expense` CHECK (`expense_ratio` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `portfolios` (
  `portfolio_id` int(11) NOT NULL AUTO_INCREMENT,
  `user_id` int(11) NOT NULL,
  `etf_id` int(11) NOT NULL,
  `portfolio_name` varchar(120) NOT NULL DEFAULT 'My Investment Portfolio',
  `investment_amount` decimal(18,2) NOT NULL,
  `monthly_contribution` decimal(18,2) NOT NULL DEFAULT 0.00,
  `investment_years` int(11) NOT NULL,
  `expected_return` decimal(8,4) NOT NULL,
  `investment_date` date DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`portfolio_id`),
  KEY `fk_portfolio_user` (`user_id`),
  KEY `fk_portfolio_etf` (`etf_id`),
  CONSTRAINT `fk_portfolio_etf` FOREIGN KEY (`etf_id`) REFERENCES `etfs` (`etf_id`),
  CONSTRAINT `fk_portfolio_user` FOREIGN KEY (`user_id`) REFERENCES `users` (`user_id`),
  CONSTRAINT `chk_investment_amount` CHECK (`investment_amount` > 0),
  CONSTRAINT `chk_investment_years` CHECK (`investment_years` > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `simulations` (
  `simulation_id` int(11) NOT NULL AUTO_INCREMENT,
  `portfolio_id` int(11) NOT NULL,
  `initial_amount` decimal(18,2) NOT NULL,
  `monthly_contribution` decimal(18,2) NOT NULL DEFAULT 0.00,
  `annual_return` decimal(8,4) NOT NULL,
  `total_years` int(11) NOT NULL,
  `final_value` decimal(18,2) NOT NULL,
  `total_contributed` decimal(18,2) NOT NULL DEFAULT 0.00,
  `estimated_profit` decimal(18,2) NOT NULL,
  `simulation_date` timestamp NOT NULL DEFAULT current_timestamp(),
  PRIMARY KEY (`simulation_id`),
  KEY `fk_simulation_portfolio` (`portfolio_id`),
  CONSTRAINT `fk_simulation_portfolio` FOREIGN KEY (`portfolio_id`) REFERENCES `portfolios` (`portfolio_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

CREATE TABLE IF NOT EXISTS `simulation_details` (
  `detail_id` int(11) NOT NULL AUTO_INCREMENT,
  `simulation_id` int(11) NOT NULL,
  `investment_year` int(11) NOT NULL,
  `starting_balance` decimal(18,2) NOT NULL,
  `annual_contribution` decimal(18,2) NOT NULL DEFAULT 0.00,
  `cumulative_capital` decimal(18,2) NOT NULL DEFAULT 0.00,
  `annual_profit` decimal(18,2) NOT NULL,
  `ending_balance` decimal(18,2) NOT NULL,
  PRIMARY KEY (`detail_id`),
  KEY `fk_detail_simulation` (`simulation_id`),
  CONSTRAINT `fk_detail_simulation` FOREIGN KEY (`simulation_id`) REFERENCES `simulations` (`simulation_id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

-- Seed default user accounts (SHA2-256)
INSERT IGNORE INTO users (full_name, username, email, password_hash) VALUES
('Administrator', 'admin', 'admin@etfsimulator.local', SHA2('admin123', 256)),
('Budi Santoso', 'investor', 'investor@etfsimulator.local', SHA2('user123', 256));

-- Seed default ETFs
INSERT IGNORE INTO etfs (ticker, etf_name, description, provider, current_price, annual_return, expense_ratio) VALUES
('VOO', 'Vanguard S&P 500 ETF', 'ETF indeks S&P 500 berbiaya rendah dari Vanguard', 'Vanguard', 550.00, 8.0000, 0.0300),
('SPY', 'SPDR S&P 500 ETF Trust', 'ETF indeks S&P 500 paling likuid dari State Street', 'State Street', 600.00, 8.0000, 0.0945),
('QQQ', 'Invesco QQQ Trust', 'ETF yang melacak indeks Nasdaq-100 sektor teknologi', 'Invesco', 650.00, 10.0000, 0.2000),
('VTI', 'Vanguard Total Stock Market ETF', 'ETF mencakup seluruh pasar saham Amerika Serikat', 'Vanguard', 300.00, 8.0000, 0.0300),
('SCHD', 'Schwab US Dividend Equity ETF', 'ETF saham dividen berkualitas tinggi di AS', 'Schwab', 27.00, 7.0000, 0.0600);
