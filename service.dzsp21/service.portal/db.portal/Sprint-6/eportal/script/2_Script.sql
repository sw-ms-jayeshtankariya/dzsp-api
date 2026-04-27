INSERT INTO tracking.valuelist (vll_listname,vll_value,vll_active,vll_created,vll_createdby,vll_modified,vll_modifiedby,vll_default,vll_display,vll_type,vll_altvalue) 
SELECT distinct
    'APPROVERGROUPTYPE',
    'MIS',
    'Y',
    SYSDATE,
    'EPORTAL',
    SYSDATE,
    'EPORTAL',
    NULL,
    NULL,
   'MIS',
    NULL
	
FROM
tracking.valuelist where NOT EXISTS ( select * from tracking.valuelist where vll_type ='General' and vll_listname='APPROVERGROUPTYPE' );

INSERT INTO tracking.valuelist (vll_listname,vll_value,vll_active,vll_created,vll_createdby,vll_modified,vll_modifiedby,vll_default,vll_display,vll_type,vll_altvalue) 
SELECT distinct
	'APPROVERGROUPTYPE',
    'General',
    'Y',
    SYSDATE,
    'EPORTAL',
    SYSDATE,
    'EPORTAL',
    NULL,
    NULL,
   'General',
    NULL
FROM
tracking.valuelist where NOT EXISTS ( select * from tracking.valuelist where vll_type ='General' and vll_listname='APPROVERGROUPTYPE' ) ;

COMMIT;
	