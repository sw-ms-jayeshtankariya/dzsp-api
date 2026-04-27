create or replace TYPE EMPLOYEE_ROLE_RECORD AS OBJECT (
	emproleid VARCHAR2(50) NULL,
	employeeid	VARCHAR2(12) NULL,
	roleid	NUMBER NULL,
	modifieddate	TIMESTAMP(3) NULL,
	modifiedby	VARCHAR2(50) NULL,
	assigndate	TIMESTAMP(3) NULL,
	expiredate	TIMESTAMP(3) NULL,
	depkeys VARCHAR2(4000) NULL
);

