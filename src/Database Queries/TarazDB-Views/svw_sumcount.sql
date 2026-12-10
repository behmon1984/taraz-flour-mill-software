CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`svw_sumcount` AS
    SELECT 
        CAST(`tarazdb`.`counters`.`DateTime` AS DATE) AS `DateTime`,
        SUM(`tarazdb`.`counters`.`BagCount`) AS `TotalCount`,
        `tarazdb`.`counters`.`ShiftID` AS `ShiftID`
    FROM
        `tarazdb`.`counters`
    GROUP BY `tarazdb`.`counters`.`ShiftID` , CAST(`tarazdb`.`counters`.`DateTime` AS DATE);
