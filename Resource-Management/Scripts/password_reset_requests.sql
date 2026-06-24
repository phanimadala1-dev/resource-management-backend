-- Run this on clove_rm if password_reset_requests does not exist yet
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
