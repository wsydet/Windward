BEGIN;
ALTER POLICY "查看全部数据" ON terrain_drafts TO authenticated, anon USING (true);
DROP POLICY "修改全部数据" ON terrain_drafts;
DROP POLICY "修改本人数据" ON terrain_drafts;
CREATE POLICY "创建公开草稿" ON terrain_drafts FOR INSERT TO authenticated, anon WITH CHECK (true);
CREATE POLICY "更新公开草稿" ON terrain_drafts FOR UPDATE TO authenticated, anon USING (true) WITH CHECK (true);
COMMIT;
