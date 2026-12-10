CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`vrpt_averagetiming` AS
    SELECT 
        CAST(`tarazdb`.`counters`.`DateTime` AS DATE) AS `DateTime`,
        PDATE(CAST(`tarazdb`.`counters`.`DateTime` AS DATE)) AS `pDateTime`,
        `svw_sumcount`.`TotalCount` AS `TotalCount`,
        `tarazdb`.`shifts`.`ShiftName` AS `ShiftName`,
        `tarazdb`.`shifts`.`LineNumber` AS `LineNumber`,
        ROUND(((TIME_TO_SEC(CAST(`tarazdb`.`counters`.`DateTime` AS TIME)) - TIME_TO_SEC(`tarazdb`.`shifts`.`StartTime`)) / `svw_sumcount`.`TotalCount`),
                0) AS `AverageSecond`,
        (TIME_TO_SEC(CAST(`tarazdb`.`counters`.`DateTime` AS TIME)) - TIME_TO_SEC(`tarazdb`.`shifts`.`StartTime`)) AS `TotalTime`,
        0 AS `PackingSpeed`
    FROM
        (((`tarazdb`.`counters`
        JOIN `tarazdb`.`shifts` ON ((`tarazdb`.`counters`.`ShiftID` = `tarazdb`.`shifts`.`ShiftID`)))
        JOIN `tarazdb`.`svw_maxtime` ON (((`tarazdb`.`counters`.`ShiftID` = `svw_maxtime`.`ShiftID`)
            AND (`tarazdb`.`counters`.`DateTime` = `svw_maxtime`.`DateTime`))))
        JOIN `tarazdb`.`svw_sumcount` ON (((CAST(`tarazdb`.`counters`.`DateTime` AS DATE) = `svw_sumcount`.`DateTime`)
            AND (`tarazdb`.`counters`.`ShiftID` = `svw_sumcount`.`ShiftID`))))
    GROUP BY `tarazdb`.`shifts`.`ShiftID` , CAST(`tarazdb`.`counters`.`DateTime` AS DATE);
