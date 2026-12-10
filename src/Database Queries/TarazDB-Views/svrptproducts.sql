CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`svrptproducts` AS
    SELECT 
        `svw_ladingcounters`.`DateTime` AS `DateTime`,
        `svw_ladingcounters`.`pDateTime` AS `pDateTime`,
        `svw_ladingcounters`.`ProductID` AS `ProductID`,
        `svw_ladingcounters`.`ProductName` AS `ProductName`,
        `svw_ladingcounters`.`LadingBagCount` AS `LadingBagCount`,
        `svw_ladingcounters`.`LadingOrStock` AS `LadingOrStock`,
        `svw_stockcounters`.`StockBagCount` AS `StockBagCount`,
        `svw_ladingcounters`.`SalesBagCount` AS `SalesBagCount`,
        `svw_ladingcounters`.`LostCount` AS `LostCount`,
        `svw_ladingcounters`.`SupervisoryLadingBagCount` AS `SupervisoryLadingBagCount`,
        0 AS `SupervisoryStockBagCount`,
        `svw_ladingcounters`.`IsProduct` AS `IsProduct`
    FROM
        (`tarazdb`.`svw_ladingcounters`
        LEFT JOIN `tarazdb`.`svw_stockcounters` ON (((`svw_ladingcounters`.`FullDateTime` = `svw_stockcounters`.`FullDateTime`)
            AND (`svw_ladingcounters`.`ProductID` = `svw_stockcounters`.`ProductID`)))) 
    UNION SELECT 
        `svw_stockcounters`.`DateTime` AS `DateTime`,
        `svw_stockcounters`.`pDateTime` AS `pDateTime`,
        `svw_stockcounters`.`ProductID` AS `ProductID`,
        `svw_stockcounters`.`ProductName` AS `ProductName`,
        `svw_ladingcounters`.`LadingBagCount` AS `LadingBagCount`,
        `svw_stockcounters`.`LadingOrStock` AS `LadingOrStock`,
        `svw_stockcounters`.`StockBagCount` AS `StockBagCount`,
        `svw_stockcounters`.`SalesBagCount` AS `SalesBagCount`,
        `svw_stockcounters`.`LostCount` AS `LostCount`,
        0 AS `SupervisoryLadingBagCount`,
        `svw_stockcounters`.`SupervisoryStockBagCount` AS `SupervisoryStockBagCount`,
        `svw_stockcounters`.`IsProduct` AS `IsProduct`
    FROM
        (`tarazdb`.`svw_stockcounters`
        LEFT JOIN `tarazdb`.`svw_ladingcounters` ON (((`svw_ladingcounters`.`FullDateTime` = `svw_stockcounters`.`FullDateTime`)
            AND (`svw_ladingcounters`.`ProductID` = `svw_stockcounters`.`ProductID`))))
    WHERE
        (`svw_ladingcounters`.`LadingOrStock` = 0);
