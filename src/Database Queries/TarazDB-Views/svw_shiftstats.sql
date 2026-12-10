CREATE 
    ALGORITHM = UNDEFINED 
    DEFINER = `root`@`localhost` 
    SQL SECURITY DEFINER
VIEW `tarazdb`.`svw_shiftstats` AS
    SELECT 
        SUM(`vrptshifts`.`TotalBagCount`) AS `TotalBagCount`,
        `vrptshifts`.`ShiftName` AS `ShiftName`,
        `vrptshifts`.`DateTime` AS `DateTime`,
        `vrptshifts`.`LineNumber` AS `LineNumber`
    FROM
        `tarazdb`.`vrptshifts`
    GROUP BY `vrptshifts`.`ShiftName`;
