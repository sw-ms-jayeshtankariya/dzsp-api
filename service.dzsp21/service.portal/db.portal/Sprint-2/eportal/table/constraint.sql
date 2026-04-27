ALTER TABLE eportal.employees
ADD CONSTRAINT emplid_pk PRIMARY KEY (EMPL_ID);



ALTER TABLE eportal.annex
ADD CONSTRAINT anxkey_pk PRIMARY KEY (ANX_KEY);



ALTER TABLE eportal.annex_department
ADD CONSTRAINT depkey_pk PRIMARY KEY (DEP_KEY);