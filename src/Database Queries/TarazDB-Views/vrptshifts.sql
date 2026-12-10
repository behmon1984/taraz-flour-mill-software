CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`vrptshifts` AS
    SELECT 
        CAST(`tarazdb`.`counters`.`DateTime` AS DATE) AS `DateTime`,
        PDATE(CAST(`tarazdb`.`counters`.`DateTime` AS DATE)) AS `pDateTime`,
        SUM(`tarazdb`.`counters`.`BagCount`) AS `TotalBagCount`,
        `tarazdb`.`shifts`.`ShiftName` AS `ShiftName`,
        `tarazdb`.`shifts`.`LineNumber` AS `LineNumber`
    FROM
        (`tarazdb`.`counters`
        JOIN `tarazdb`.`shifts` ON ((`tarazdb`.`counters`.`ShiftID` = `tarazdb`.`shifts`.`ShiftID`)))
    GROUP BY `tarazdb`.`counters`.`ShiftID` , CAST(`tarazdb`.`counters`.`DateTime` AS DATE);
