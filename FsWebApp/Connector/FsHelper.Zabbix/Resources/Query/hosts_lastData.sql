Select * From
(
SELECT 
   h.name,h.host,  i.name as itemName, i.hostid, i.key_, hu.value, FROM_UNIXTIME(hu.clock) as UpdateAt, hu.clock #, i.*, ld.*
FROM
    items i
    join hosts h on h.hostid = i.hostid
        INNER JOIN
    (SELECT 
        itemid, MAX(clock) AS lastUpdate
    FROM
        history_uint
    GROUP BY itemid) AS ld ON i.itemid = ld.itemid
    inner join 
    (select * from history_uint ) as hu on hu.itemid = ld.itemid and hu.clock = ld.lastUpdate
#    where
#    key_ like 'system.cpu.util[,idle]%'
    # i.name  like '%cpu%'
    union all
    
    SELECT 
   h.name,h.host,  i.name as itemName, i.hostid, i.key_, h.value, FROM_UNIXTIME(h.clock) as UpdateAt, h.clock #, i.*, ld.*
FROM
    items i
    join hosts h on h.hostid = i.hostid
        INNER JOIN
    (SELECT 
        itemid, MAX(clock) AS lastUpdate
    FROM
        history
    GROUP BY itemid) AS ld ON i.itemid = ld.itemid
    inner join 
    (select * from history ) as h on h.itemid = ld.itemid and h.clock = ld.lastUpdate
   
   ) LastData
   where
    key_ like 'icmpping'
    # i.name  like '%cpu%'
    ;
    
 /*   
    select * from items i
    	where i.key_ like 'system.cpu.util[,idle]%';
    
    select * from history 
    where itemid in (
    select itemid from  items i
    	where i.key_ like 'system.cpu.util[,idle]%'
    
    )
    
    */