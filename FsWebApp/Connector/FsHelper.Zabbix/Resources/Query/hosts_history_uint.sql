
SELECT 
   h.name,h.host,  i.name as itemName, i.hostid, i.key_, hu.value, hu.clock, i.*, ld.*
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
    ;
    

select * from 
( SELECT 
    itemid, MAX(clock) AS lastUpdate
FROM
    history_uint
GROUP BY itemid
)  as last 
 inner join 
 history_uint hu on hu.itemid = last.itemid and hu.clock = last.lastUpdate
 
;




# 23289	1534127289	584178	920593900
# 23293	1534127893	1533290478	276573500

SELECT 
    *
FROM
    history_uint
WHERE
    itemid = 28260
ORDER BY clock DESC;


SELECT 
    *
FROM
    history_uint
WHERE
    itemid = 23293
ORDER BY clock DESC;

