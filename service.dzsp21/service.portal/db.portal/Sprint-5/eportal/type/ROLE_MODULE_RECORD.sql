create or replace TYPE ROLE_MODULE_RECORD AS OBJECT (
  id NUMBER NULL,
  roleid NUMBER NULL,
  moduleid NUMBER NULL,
  isview NUMBER(1) NULL,
  isadd NUMBER(1) NULL,
  isedit NUMBER(1) NULL,
  isdelete NUMBER(1) NULL, 
  createdby VARCHAR(12) NULL, 
  createddate timestamp (3) NULL,
  modifiedby VARCHAR(12) NULL,
  modifieddate timestamp (3) NULL
);