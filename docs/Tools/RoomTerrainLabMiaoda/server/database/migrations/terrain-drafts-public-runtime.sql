BEGIN;
-- The supported backend connection uses dataloom_user, rather than assuming
-- membership in the authenticated/anon Postgres role names. This table holds
-- explicitly public, unadopted drafts; there is no visitor DELETE policy.
ALTER POLICY "查看全部数据" ON terrain_drafts TO PUBLIC USING (true);
ALTER POLICY "创建公开草稿" ON terrain_drafts TO PUBLIC WITH CHECK (true);
ALTER POLICY "更新公开草稿" ON terrain_drafts TO PUBLIC USING (true) WITH CHECK (true);
COMMIT;
