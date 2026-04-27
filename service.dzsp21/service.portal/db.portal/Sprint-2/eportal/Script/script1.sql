insert into eportal.ANNEX_department (DEP_KEY,DEP_DESCRIPTION, ANX_KEY, ANX_NO)
select D.DEP_KEY,D.DEP_DESCRIPTION, A.ANX_KEY, A.ANX_NO from dzsp.departments D
        inner join dzsp.Annex A on D.Anx_Key = A.Anx_key where not exists(select ad.DEP_KEY from eportal.ANNEX_department ad );
commit;


        
insert into eportal.Annex (ANX_KEY, ANX_NO, ANX_DESCRIPTION, ANX_ACTIVE)
select ANX_KEY, ANX_NO, ANX_DESCRIPTION, ANX_ACTIVE from dzsp.Annex  where not exists(select a.ANX_KEY from eportal.ANNEX a );

commit;



insert into eportal.PLC (plc_key,plc_code,job_description,plc_createdby, plc_created, plc_modifiedby,plc_modified,dep_key, plc_description, plc_archive)
select  plc_key,plc_code,job_description,plc_createdby, plc_created, plc_modifiedby,plc_modified,dep_key, plc_description, plc_archive from Tracking.PLC  where not exists(select p.plc_key from eportal.PLC p );

commit;