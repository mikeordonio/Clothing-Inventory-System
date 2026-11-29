-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Dec 07, 2024 at 10:26 AM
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
-- Database: `cosmeticsclothingsystem`
--

-- --------------------------------------------------------

--
-- Table structure for table `tbcategory`
--

CREATE TABLE `tbcategory` (
  `CategoryID` int(11) NOT NULL,
  `CatName` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbcategory`
--

INSERT INTO `tbcategory` (`CategoryID`, `CatName`) VALUES
(1, '123'),
(2, 'qwe'),
(3, 'qwe'),
(5, 'mike'),
(6, '2415151');

-- --------------------------------------------------------

--
-- Table structure for table `tbproducts`
--

CREATE TABLE `tbproducts` (
  `pid` int(11) NOT NULL,
  `pname` varchar(100) NOT NULL,
  `pdescription` varchar(100) NOT NULL,
  `pqty` int(11) NOT NULL,
  `pcategory` varchar(100) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `tbproducts`
--

INSERT INTO `tbproducts` (`pid`, `pname`, `pdescription`, `pqty`, `pcategory`) VALUES
(2, '2213', '212', 2, 'qwe'),
(3, 'qweqweqw', 'qwewqeqwe', 12321, 'qwe'),
(4, '123', '22', 123, 'qwe'),
(7, '123', '2', 1, '2415151');

-- --------------------------------------------------------

--
-- Table structure for table `userinfo`
--

CREATE TABLE `userinfo` (
  `ID` int(255) NOT NULL,
  `Username` varchar(100) NOT NULL,
  `Fullname` varchar(100) NOT NULL,
  `Password` varchar(20) NOT NULL,
  `Phone` varchar(11) NOT NULL,
  `DateCreated` date NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `userinfo`
--

INSERT INTO `userinfo` (`ID`, `Username`, `Fullname`, `Password`, `Phone`, `DateCreated`) VALUES
(3, 'qwe', '512561212152', 'a665a45920422f9d417e', '22122122121', '2024-12-07'),
(4, '123', '123', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(6, 'qwe', '512561212152', 'a665a45920422f9d417e', '22122122121', '2024-12-07'),
(7, 'Admin', 'Dave Francis Navarro', '123', '2147483647', '2024-12-07'),
(8, 'qwe', 'qwe', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(9, 'qwe', '512561212152', 'a665a45920422f9d417e', '22122122121', '2024-12-07'),
(10, '2213', '12321', '489cd5dbc708c7e541de', '2147483647', '2024-12-07'),
(11, 'Admin', 'Dave Francis Navarro', 'a665a45920422f9d417e', '2147483647', '2024-12-07'),
(12, 'qwe', '512561212152', 'a665a45920422f9d417e', '22122122121', '2024-12-07'),
(13, '123', 'qwe', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(14, '123', 'qwe', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(15, '123', '123', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(16, 'qwe', 'qwe', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(17, '123', 'qwe', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(18, '123', '123', '489cd5dbc708c7e541de', '22122122121', '2024-12-07'),
(19, '123', '123', '123', '12322112321', '2024-12-07');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `tbcategory`
--
ALTER TABLE `tbcategory`
  ADD PRIMARY KEY (`CategoryID`);

--
-- Indexes for table `tbproducts`
--
ALTER TABLE `tbproducts`
  ADD PRIMARY KEY (`pid`);

--
-- Indexes for table `userinfo`
--
ALTER TABLE `userinfo`
  ADD PRIMARY KEY (`ID`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `tbcategory`
--
ALTER TABLE `tbcategory`
  MODIFY `CategoryID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT for table `tbproducts`
--
ALTER TABLE `tbproducts`
  MODIFY `pid` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=8;

--
-- AUTO_INCREMENT for table `userinfo`
--
ALTER TABLE `userinfo`
  MODIFY `ID` int(255) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=20;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
