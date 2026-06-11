-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Jun 11, 2026 at 05:13 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `retailshop`
--

-- --------------------------------------------------------

--
-- Table structure for table `products`
--

CREATE TABLE `products` (
  `id` int(11) NOT NULL,
  `productn` varchar(255) NOT NULL,
  `productp` int(11) NOT NULL,
  `stocks` int(11) NOT NULL,
  `class` varchar(255) DEFAULT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `products`
--

INSERT INTO `products` (`id`, `productn`, `productp`, `stocks`, `class`, `created_at`) VALUES
(1, 'Lucky Me Pancit Canton', 25, 98, 'Instant Noodles', '2025-03-08 03:44:55'),
(2, 'Lucky Me Beef Mami', 30, 90, 'Instant Noodles', '2025-03-08 03:44:55'),
(3, 'Lucky Me Chicken Mami', 30, 83, 'Instant Noodles', '2025-03-08 03:44:55'),
(4, 'Nissin Cup Noodles - Seafood', 35, 70, 'Instant Noodles', '2025-03-08 03:44:55'),
(5, 'Nissin Cup Noodles - Beef', 35, 75, 'Instant Noodles', '2025-03-08 03:44:55'),
(6, 'Nissin Yakisoba', 40, 59, 'Instant Noodles', '2025-03-08 03:44:55'),
(7, 'Payless Pancit Canton', 20, 90, 'Instant Noodles', '2025-03-08 03:44:55'),
(8, 'Payless Xtra Big', 45, 49, 'Instant Noodles', '2025-03-08 03:44:55'),
(9, 'Maggi Chicken Noodles', 28, 80, 'Instant Noodles', '2025-03-08 03:44:55'),
(10, 'Maggi Curry Noodles', 30, 65, 'Instant Noodles', '2025-03-08 03:44:55'),
(11, 'Lucky Me Jjamppong', 50, 40, 'Instant Noodles', '2025-03-08 03:44:55'),
(12, 'Samyang Spicy Noodles', 80, 30, 'Instant Noodles', '2025-03-08 03:44:55'),
(13, 'Bear Brand 150g', 50, 48, 'Milk', '2025-03-08 03:44:55'),
(14, 'Bear Brand 300g', 95, 39, 'Milk', '2025-03-08 03:44:55'),
(15, 'Alaska Powdered Milk 150g', 45, 58, 'Milk', '2025-03-08 03:44:55'),
(16, 'Alaska Powdered Milk 300g', 85, 35, 'Milk', '2025-03-08 03:44:55'),
(17, 'Nido 150g', 120, 30, 'Milk', '2025-03-08 03:44:55'),
(18, 'Nido 300g', 230, 25, 'Milk', '2025-03-08 03:44:55'),
(19, 'Milo 150g', 55, 80, 'Milk', '2025-03-08 03:44:55'),
(20, 'Milo 300g', 105, 40, 'Milk', '2025-03-08 03:44:55'),
(21, 'Ovaltine 150g', 60, 55, 'Milk', '2025-03-08 03:44:55'),
(22, 'Ovaltine 300g', 115, 30, 'Milk', '2025-03-08 03:44:55'),
(23, 'Dutch Mill Yogurt Drink', 25, 90, 'Milk', '2025-03-08 03:44:55'),
(24, 'Nestlé Fresh Milk 1L', 95, 20, 'Milk', '2025-03-08 03:44:55'),
(25, 'Piattos Cheese 85g', 30, 80, 'Chips', '2025-03-08 03:44:55'),
(26, 'Piattos Sour Cream 85g', 30, 75, 'Chips', '2025-03-08 03:44:55'),
(27, 'Nova Multigrain 85g', 32, 85, 'Chips', '2025-03-08 03:44:55'),
(28, 'Tostillas Barbecue 85g', 28, 90, 'Chips', '2025-03-08 03:44:55'),
(29, 'Vcut Spicy BBQ 85g', 30, 80, 'Chips', '2025-03-08 03:44:55'),
(30, 'Mr. Chips 85g', 28, 95, 'Chips', '2025-03-08 03:44:55'),
(31, 'Tortillos Cheese 85g', 32, 85, 'Chips', '2025-03-08 03:44:55'),
(32, 'Roller Coaster 85g', 35, 70, 'Chips', '2025-03-08 03:44:55'),
(33, 'Clover Chips 85g', 28, 100, 'Chips', '2025-03-08 03:44:55'),
(34, 'Chippy BBQ 85g', 28, 87, 'Chips', '2025-03-08 03:44:55'),
(35, 'Chippy Chili & Cheese 85g', 30, 74, 'Chips', '2025-03-08 03:44:55'),
(36, 'Leslie’s Cheezy 85g', 30, 85, 'Chips', '2025-03-08 03:44:55'),
(37, 'Cobra Energy Drink', 35, 60, 'Beverages', '2025-03-08 03:44:55'),
(38, 'Gatorade Blue Bolt 500ml', 45, 55, 'Beverages', '2025-03-08 03:44:55'),
(39, 'Gatorade Orange 500ml', 45, 49, 'Beverages', '2025-03-08 03:44:55'),
(40, 'Lipton Iced Tea 500ml', 40, 65, 'Beverages', '2025-03-08 03:44:55'),
(41, 'Summit Water 500ml', 15, 100, 'Beverages', '2025-03-08 03:44:55'),
(42, 'Absolute Water 1L', 30, 75, 'Beverages', '2025-03-08 03:44:55'),
(43, 'Nature’s Spring 500ml', 15, 110, 'Beverages', '2025-03-08 03:44:55'),
(44, 'Mountain Dew 500ml', 25, 85, 'Beverages', '2025-03-08 03:44:55'),
(45, 'Sprite 500ml', 25, 73, 'Beverages', '2025-03-08 03:44:55'),
(46, 'Pepsi 500ml', 25, 70, 'Beverages', '2025-03-08 03:44:55'),
(47, 'Royal Tru-Orange 500ml', 25, 90, 'Beverages', '2025-03-08 03:44:55'),
(48, 'C2 Green Tea Apple 500ml', 30, 92, 'Beverages', '2025-03-08 03:44:55'),
(49, 'Marlboro Red', 150, 30, 'Cigarettes', '2025-03-08 03:44:55'),
(50, 'Marlboro Gold', 150, 25, 'Cigarettes', '2025-03-08 03:44:55'),
(51, 'Marlboro Black Menthol', 160, 20, 'Cigarettes', '2025-03-08 03:44:55'),
(52, 'Winston Red', 140, 35, 'Cigarettes', '2025-03-08 03:44:55'),
(53, 'Winston Blue', 140, 30, 'Cigarettes', '2025-03-08 03:44:55'),
(54, 'Hope Blue', 120, 40, 'Cigarettes', '2025-03-08 03:44:55'),
(55, 'Hope Green Menthol', 125, 35, 'Cigarettes', '2025-03-08 03:44:55'),
(56, 'Fortune Blue', 130, 45, 'Cigarettes', '2025-03-08 03:44:55'),
(57, 'Fortune Red', 130, 40, 'Cigarettes', '2025-03-08 03:44:55'),
(58, 'Champion Menthol', 110, 49, 'Cigarettes', '2025-03-08 03:44:55'),
(59, 'Philip Morris Black', 145, 25, 'Cigarettes', '2025-03-08 03:44:55'),
(60, 'Camel Yellow', 140, 30, 'Cigarettes', '2025-03-08 03:44:55'),
(61, 'RC Cola 1.5L', 55, 40, 'Soft Drinks', '2025-03-08 03:44:55'),
(62, 'Coca-Cola 1.5L', 85, 35, 'Soft Drinks', '2025-03-08 03:44:55'),
(63, 'Pepsi 1.5L', 75, 30, 'Soft Drinks', '2025-03-08 03:44:55'),
(64, 'Sprite 1.5L', 80, 28, 'Soft Drinks', '2025-03-08 03:44:55'),
(65, 'Mountain Dew 1.5L', 70, 25, 'Soft Drinks', '2025-03-08 03:44:55'),
(66, 'Royal Tru-Orange 1.5L', 75, 40, 'Soft Drinks', '2025-03-08 03:44:55'),
(67, 'Coca-Cola 500ml', 30, 60, 'Soft Drinks', '2025-03-08 03:44:55'),
(68, 'Pepsi 500ml', 28, 70, 'Soft Drinks', '2025-03-08 03:44:55'),
(69, 'Sprite 500ml', 30, 73, 'Soft Drinks', '2025-03-08 03:44:55'),
(70, 'RC Cola 500ml', 25, 75, 'Soft Drinks', '2025-03-08 03:44:55'),
(71, 'Mountain Dew 500ml', 28, 85, 'Soft Drinks', '2025-03-08 03:44:55'),
(72, 'Royal Tru-Orange 500ml', 30, 50, 'Soft Drinks', '2025-03-08 03:44:55'),
(73, 'Argentina Corned Beef 150g', 45, 69, 'Canned Goods', '2025-03-08 03:44:55'),
(74, 'Argentina Meat Loaf 150g', 35, 65, 'Canned Goods', '2025-03-08 03:44:55'),
(75, '555 Sardines 155g', 20, 100, 'Canned Goods', '2025-03-08 03:44:55'),
(76, 'Ligo Sardines 155g', 22, 90, 'Canned Goods', '2025-03-08 03:44:55'),
(77, 'Century Tuna Flakes 155g', 30, 68, 'Canned Goods', '2025-03-08 03:44:55'),
(78, 'Mega Sardines 155g', 25, 85, 'Canned Goods', '2025-03-08 03:44:55'),
(79, 'CDO Karne Norte 150g', 32, 75, 'Canned Goods', '2025-03-08 03:44:55'),
(80, 'Purefoods Corned Beef 150g', 48, 60, 'Canned Goods', '2025-03-08 03:44:55'),
(81, 'Purefoods Luncheon Meat 150g', 55, 50, 'Canned Goods', '2025-03-08 03:44:55'),
(82, 'Maling Luncheon Meat 150g', 60, 45, 'Canned Goods', '2025-03-08 03:44:55'),
(83, '555 Mackerel 155g', 35, 55, 'Canned Goods', '2025-03-08 03:44:55'),
(84, 'Young’s Town Sardines 155g', 20, 107, 'Canned Goods', '2025-03-08 03:44:55'),
(85, 'Silver Swan Soy Sauce 1L', 80, 25, 'Condiments', '2025-03-08 03:44:55'),
(86, 'Datu Puti Vinegar 1L', 75, 30, 'Condiments', '2025-03-08 03:44:55'),
(87, 'Silver Swan Fish Sauce 1L', 85, 20, 'Condiments', '2025-03-08 03:44:55'),
(88, 'UFC Banana Ketchup 1L', 70, 35, 'Condiments', '2025-03-08 03:44:55'),
(89, 'Del Monte Ketchup 1L', 75, 28, 'Condiments', '2025-03-08 03:44:55'),
(90, 'Jufran Banana Ketchup 1L', 65, 39, 'Condiments', '2025-03-08 03:44:55'),
(91, 'Datu Puti Toyo 500ml', 50, 50, 'Condiments', '2025-03-08 03:44:55'),
(92, 'Silver Swan Vinegar 500ml', 45, 60, 'Condiments', '2025-03-08 03:44:55'),
(93, 'Mang Tomas All Purpose Sauce 550g', 90, 25, 'Condiments', '2025-03-08 03:44:55'),
(94, 'Lucky Me Liquid Seasoning 250ml', 55, 29, 'Condiments', '2025-03-08 03:44:55'),
(95, 'Mama Sita’s Oyster Sauce 500ml', 100, 20, 'Condiments', '2025-03-08 03:44:55'),
(96, 'Knorr Liquid Seasoning 500ml', 110, 18, 'Condiments', '2025-03-08 03:44:55');

-- --------------------------------------------------------

--
-- Table structure for table `rsaccounts`
--

CREATE TABLE `rsaccounts` (
  `id` int(11) NOT NULL,
  `username` varchar(255) NOT NULL,
  `password` varchar(255) NOT NULL,
  `role` enum('Admin','Member') NOT NULL,
  `created_at` timestamp NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `rsaccounts`
--

INSERT INTO `rsaccounts` (`id`, `username`, `password`, `role`, `created_at`) VALUES
(1, 'admin', '123', 'Admin', '2025-02-18 23:07:26'),
(2, 'member', '123', 'Member', '2025-02-18 23:07:26');

-- --------------------------------------------------------

--
-- Table structure for table `sales_history`
--

CREATE TABLE `sales_history` (
  `id` int(11) NOT NULL,
  `price` int(11) DEFAULT NULL,
  `product` varchar(255) DEFAULT NULL,
  `quantity` int(11) DEFAULT NULL,
  `sale_date` timestamp NOT NULL DEFAULT current_timestamp(),
  `status` varchar(50) DEFAULT 'Sold'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Indexes for dumped tables
--

--
-- Indexes for table `products`
--
ALTER TABLE `products`
  ADD PRIMARY KEY (`id`);

--
-- Indexes for table `rsaccounts`
--
ALTER TABLE `rsaccounts`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `username` (`username`);

--
-- Indexes for table `sales_history`
--
ALTER TABLE `sales_history`
  ADD PRIMARY KEY (`id`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `products`
--
ALTER TABLE `products`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=104;

--
-- AUTO_INCREMENT for table `rsaccounts`
--
ALTER TABLE `rsaccounts`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;

--
-- AUTO_INCREMENT for table `sales_history`
--
ALTER TABLE `sales_history`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
