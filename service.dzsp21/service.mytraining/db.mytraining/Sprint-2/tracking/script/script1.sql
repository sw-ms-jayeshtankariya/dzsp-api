    
 UPDATE tracking.valuelist SET vll_value='Certificate', vll_type='CERTIFICATE' WHERE 
     vll_listname = 'CLASSIFICATION' AND vll_type='CERTIFICATION';
 commit;
 
 INSERT INTO tracking.valuelist (   
    vll_listname,
    vll_value,
    vll_active,
    vll_created,
    vll_createdby,
    vll_modified,
    vll_modifiedby,
    vll_default,
    vll_display,
    vll_type,
    vll_altvalue) 
SELECT distinct
    'CLASSIFICATION',
    'Course',
    'Y',
    SYSDATE,
    'TRACKING',
    SYSDATE,
    'TRACKING',
    NULL,
    NULL,
   'COURSE',
    NULL
FROM
    tracking.valuelist where NOT EXISTS ( select * from tracking.valuelist where vll_type ='COURSE' and vll_listname='CLASSIFICATION' ) ;
commit;    