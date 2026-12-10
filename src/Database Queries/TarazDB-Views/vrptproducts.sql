CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`vrptproducts` AS
    SELECT 
        `svrptproducts`.`DateTime` AS `DateTime`,
        `svrptproducts`.`pDateTime` AS `pDateTime`,
        `svrptproducts`.`ProductID` AS `ProductID`,
        `svrptproducts`.`ProductName` AS `ProductName`,
        SUM((IFNULL(`svrptproducts`.`LadingBagCount`, 0) + IFNULL(`svrptproducts`.`StockBagCount`, 0))) AS `BagCount`,
        SUM(IFNULL(`svrptproducts`.`LadingBagCount`, 0)) AS `LadingBagCount`,
        SUM(IFNULL(`svrptproducts`.`StockBagCount`, 0)) AS `StockBagCount`,
        `svrptproducts`.`SalesBagCount` AS `SalesBagCount`,
        `svrptproducts`.`LostCount` AS `LostCount`,
        `svrptproducts`.`SupervisoryLadingBagCount` AS `SupervisoryLadingBagCount`,
        `svrptproducts`.`SupervisoryStockBagCount` AS `SupervisoryStockBagCount`,
        `svrptproducts`.`LadingOrStock` AS `LadingOrStock`,
        `svrptproducts`.`IsProduct` AS `IsProduct`,
        0 AS `PreviousStockCount`
    FROM
        `tarazdb`.`svrptproducts`
    GROUP BY `svrptproducts`.`DateTime` , `svrptproducts`.`ProductID`
    ORDER BY `svrptproducts`.`DateTime`;
