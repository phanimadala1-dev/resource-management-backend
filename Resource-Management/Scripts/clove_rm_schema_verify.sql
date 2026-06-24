-- ============================================================
-- Clove RM — Schema verification & missing table fix
-- Run on database: clove_rm
-- ============================================================

USE clove_rm;

-- 1) List all tables the API expects (28 tables)
SELECT TABLE_NAME
FROM information_schema.TABLES
WHERE TABLE_SCHEMA = 'clove_rm'
  AND TABLE_NAME IN (
    'branches', 'roles', 'users', 'projects', 'user_assigned_projects',
    'project_customer_info', 'project_team_members',
    'scope_items', 'scope_sub_points', 'milestones', 'action_points',
    'tasks', 'task_assignees', 'invoices', 'receivables', 'salaries',
    'attendance', 'leaves', 'reports', 'announcements', 'audit_log',
    'notifications', 'login_attempts', 'password_reset_requests',
    'es_posts', 'es_recognitions', 'es_gallery_albums', 'es_gallery_photos', 'es_post_reactions'
  )
ORDER BY TABLE_NAME;

-- 2) Show missing tables (should return 0 rows if complete)
SELECT expected.tbl AS missing_table
FROM (
  SELECT 'branches' AS tbl UNION ALL SELECT 'roles' UNION ALL SELECT 'users'
  UNION ALL SELECT 'projects' UNION ALL SELECT 'user_assigned_projects'
  UNION ALL SELECT 'project_customer_info' UNION ALL SELECT 'project_team_members'
  UNION ALL SELECT 'scope_items' UNION ALL SELECT 'scope_sub_points'
  UNION ALL SELECT 'milestones' UNION ALL SELECT 'action_points'
  UNION ALL SELECT 'tasks' UNION ALL SELECT 'task_assignees'
  UNION ALL SELECT 'invoices' UNION ALL SELECT 'receivables' UNION ALL SELECT 'salaries'
  UNION ALL SELECT 'attendance' UNION ALL SELECT 'leaves' UNION ALL SELECT 'reports'
  UNION ALL SELECT 'announcements' UNION ALL SELECT 'audit_log'
  UNION ALL SELECT 'notifications' UNION ALL SELECT 'login_attempts'
  UNION ALL SELECT 'password_reset_requests'
  UNION ALL SELECT 'es_posts' UNION ALL SELECT 'es_recognitions'
  UNION ALL SELECT 'es_gallery_albums' UNION ALL SELECT 'es_gallery_photos'
  UNION ALL SELECT 'es_post_reactions'
) expected
LEFT JOIN information_schema.TABLES t
  ON t.TABLE_SCHEMA = 'clove_rm' AND t.TABLE_NAME = expected.tbl
WHERE t.TABLE_NAME IS NULL;

-- 3) ONLY new table beyond original schema (create if missing)
CREATE TABLE IF NOT EXISTS password_reset_requests (
  id           INT          NOT NULL AUTO_INCREMENT,
  user_id      INT          NOT NULL,
  status       VARCHAR(20)  NOT NULL DEFAULT 'Pending',
  reason       TEXT         NULL,
  requested_at TIMESTAMP    NOT NULL DEFAULT CURRENT_TIMESTAMP,
  resolved_by  INT          NULL,
  resolved_at  TIMESTAMP    NULL,
  PRIMARY KEY (id),
  KEY idx_prr_user (user_id),
  KEY idx_prr_status (status),
  CONSTRAINT fk_prr_user FOREIGN KEY (user_id) REFERENCES users (user_id) ON DELETE CASCADE,
  CONSTRAINT fk_prr_resolver FOREIGN KEY (resolved_by) REFERENCES users (user_id) ON DELETE SET NULL
);
