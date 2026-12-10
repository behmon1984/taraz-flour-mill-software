CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`svw_ladingcounters` AS
    SELECT 
        `tarazdb`.`counters`.`DateTime` AS `FullDateTime`,
        CAST(`tarazdb`.`counters`.`DateTime` AS DATE) AS `DateTime`,
        PDATE(CAST(`tarazdb`.`counters`.`DateTime` AS DATE)) AS `pDateTime`,
        `tarazdb`.`products`.`ProductID` AS `ProductID`,
        `tarazdb`.`products`.`ProductName` AS `ProductName`,
        `tarazdb`.`counters`.`BagCount` AS `LadingBagCount`,
        `tarazdb`.`counters`.`LadingOrStock` AS `LadingOrStock`,
        IFNULL(`tarazdb`.`salereceipts`.`BagCount`, 0) AS `SalesBagCount`,
        IFNULL(`tarazdb`.`lostbags`.`LostCount`, 0) AS `LostCount`,
        IFNULL(`tarazdb`.`supervisoritycontrol`.`MachineCounter`,
                0) AS `SupervisoryLadingBagCount`,
        `tarazdb`.`products`.`IsProduct` AS `IsProduct`
    FROM
        (((((`tarazdb`.`counters`
        JOIN `tarazdb`.`silos` ON ((`tarazdb`.`counters`.`SiloID` = `tarazdb`.`silos`.`SiloID`)))
        JOIN `tarazdb`.`products` ON ((`tarazdb`.`silos`.`ProductID` = `tarazdb`.`products`.`ProductID`)))
        LEFT JOIN `tarazdb`.`salereceipts` ON (((`tarazdb`.`products`.`ProductID` = `tarazdb`.`salereceipts`.`ProductID`)
            AND (CAST(`tarazdb`.`counters`.`DateTime` AS DATE) = CAST(`tarazdb`.`salereceipts`.`DateTime` AS DATE)))))
        LEFT JOIN `tarazdb`.`lostbags` ON ((CAST(`tarazdb`.`counters`.`DateTime` AS DATE) = CAST(`tarazdb`.`lostbags`.`DateTime` AS DATE))))
        LEFT JOIN `tarazdb`.`supervisoritycontrol` ON ((CAST(`tarazdb`.`counters`.`DateTime` AS DATE) = CAST(`tarazdb`.`supervisoritycontrol`.`DateTime`
            AS DATE))))
    WHERE
        (`tarazdb`.`counters`.`LadingOrStock` = 1);
