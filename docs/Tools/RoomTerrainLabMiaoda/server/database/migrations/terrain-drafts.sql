BEGIN;
CREATE TABLE terrain_drafts (
  id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  payload jsonb NOT NULL,
  base_snapshot text,
  version integer NOT NULL DEFAULT 1,
  _created_at TIMESTAMP(3) WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
  _created_by user_profile DEFAULT (CASE WHEN current_setting('app.user_id', TRUE) = '' THEN NULL ELSE concat('(', current_setting('app.user_id', TRUE), ')')::user_profile END),
  _updated_at TIMESTAMP(3) WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP,
  _updated_by user_profile DEFAULT (CASE WHEN current_setting('app.user_id', TRUE) = '' THEN NULL ELSE concat('(', current_setting('app.user_id', TRUE), ')')::user_profile END)
);
ALTER TABLE terrain_drafts ENABLE ROW LEVEL SECURITY;
CREATE POLICY service_role_bypass_policy ON terrain_drafts TO service_role USING (true);
CREATE POLICY "修改全部数据" ON terrain_drafts AS PERMISSIVE FOR ALL TO authenticated USING (false);
CREATE POLICY "查看全部数据" ON terrain_drafts AS PERMISSIVE FOR SELECT TO authenticated, anon USING (false);
CREATE POLICY "修改本人数据" ON terrain_drafts AS PERMISSIVE FOR ALL TO authenticated USING (false);
COMMENT ON TABLE terrain_drafts IS 'Unadopted terrain drafts. Access through the app API by an unguessable draft UUID; Unity baseline is published separately.';
COMMIT;
