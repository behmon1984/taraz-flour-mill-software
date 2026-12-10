CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`svw_maxtime` AS
    SELECT 
        MAX(`tarazdb`.`counters`.`DateTime`) AS `DateTime`,
        `tarazdb`.`counters`.`ShiftID` AS `ShiftID`
    FROM
        `tarazdb`.`counters`
    GROUP BY `tarazdb`.`counters`.`ShiftID` , CAST(`tarazdb`.`counters`.`DateTime` AS DATE);
