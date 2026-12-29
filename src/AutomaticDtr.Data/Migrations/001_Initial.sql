-- Calendar dates and attendance times are Philippine local time. System event
-- timestamps have an _utc suffix. Minutes since midnight range from 0 to 1439.
CREATE TABLE users (
    id            INTEGER PRIMARY KEY,
    username      TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (trim(username) <> '' AND username = trim(username)),
    password_hash TEXT NOT NULL CHECK (length(trim(password_hash)) > 0),
    role          TEXT NOT NULL CHECK (role IN ('Admin', 'HR')),
    is_active     INTEGER NOT NULL DEFAULT 1 CHECK (is_active IN (0, 1)),
    created_utc   TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
) STRICT;

CREATE TABLE departments (
    id   INTEGER PRIMARY KEY,
    name TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (trim(name) <> '')
) STRICT;

-- A lower end minute than start minute means that the shift ends the next day.
CREATE TABLE shifts (
    id            INTEGER PRIMARY KEY,
    name          TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (trim(name) <> ''),
    start_minute  INTEGER NOT NULL CHECK (start_minute BETWEEN 0 AND 1439),
    end_minute    INTEGER NOT NULL CHECK (end_minute BETWEEN 0 AND 1439 AND end_minute <> start_minute),
    grace_minutes INTEGER NOT NULL DEFAULT 0 CHECK (grace_minutes BETWEEN 0 AND 1439)
) STRICT;

CREATE TABLE shift_breaks (
    shift_id       INTEGER NOT NULL REFERENCES shifts(id),
    offset_minutes INTEGER NOT NULL CHECK (offset_minutes BETWEEN 0 AND 1439),
    duration_minutes INTEGER NOT NULL CHECK (duration_minutes BETWEEN 1 AND 1440 - offset_minutes),
    is_paid        INTEGER NOT NULL DEFAULT 0 CHECK (is_paid IN (0, 1)),
    PRIMARY KEY (shift_id, offset_minutes)
) STRICT;

CREATE TABLE employees (
    id                INTEGER PRIMARY KEY,
    employee_no       TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (trim(employee_no) <> '' AND employee_no = trim(employee_no)),
    biometric_user_id TEXT NOT NULL UNIQUE CHECK (trim(biometric_user_id) <> '' AND biometric_user_id = trim(biometric_user_id)),
    full_name         TEXT NOT NULL CHECK (trim(full_name) <> ''),
    is_active         INTEGER NOT NULL DEFAULT 1 CHECK (is_active IN (0, 1)),
    created_utc       TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
) STRICT;
CREATE INDEX employees_by_name ON employees(full_name COLLATE NOCASE);

CREATE TABLE employee_assignments (
    employee_id    INTEGER NOT NULL REFERENCES employees(id),
    effective_from TEXT NOT NULL CHECK (date(effective_from, '+0 days') IS effective_from),
    department_id  INTEGER NOT NULL REFERENCES departments(id),
    position       TEXT NOT NULL CHECK (trim(position) <> ''),
    shift_id       INTEGER NOT NULL REFERENCES shifts(id),
    rest_day_iso   INTEGER NOT NULL CHECK (rest_day_iso BETWEEN 1 AND 7),
    PRIMARY KEY (employee_id, effective_from)
) STRICT;
CREATE INDEX assignments_by_department ON employee_assignments(department_id, effective_from);

-- Wages and policies are versioned. For a given date use the last effective
-- version, breaking same-day ties by the most recent id.
CREATE TABLE wage_history (
    id             INTEGER PRIMARY KEY,
    employee_id    INTEGER NOT NULL REFERENCES employees(id),
    effective_from TEXT NOT NULL CHECK (date(effective_from, '+0 days') IS effective_from),
    rate_type      TEXT NOT NULL CHECK (rate_type IN ('Daily', 'Hourly', 'Monthly')),
    rate_centavos  INTEGER NOT NULL CHECK (rate_centavos > 0),
    created_by     INTEGER NOT NULL REFERENCES users(id),
    created_utc    TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UNIQUE (id, employee_id)
) STRICT;
CREATE INDEX wages_by_date ON wage_history(employee_id, effective_from DESC, id DESC);

-- 10000 basis points (bp) = 100%. Premium OT is multiplied by the day rate.
-- The half-day policy and monthly divisor are intentionally unset until chosen.
CREATE TABLE pay_rules (
    id                        INTEGER PRIMARY KEY,
    effective_from            TEXT NOT NULL CHECK (date(effective_from, '+0 days') IS effective_from),
    standard_minutes          INTEGER NOT NULL CHECK (standard_minutes BETWEEN 1 AND 1440),
    ordinary_bp               INTEGER NOT NULL CHECK (ordinary_bp >= 0),
    rest_bp                   INTEGER NOT NULL CHECK (rest_bp >= 0),
    special_bp                INTEGER NOT NULL CHECK (special_bp >= 0),
    special_rest_bp           INTEGER NOT NULL CHECK (special_rest_bp >= 0),
    regular_holiday_bp        INTEGER NOT NULL CHECK (regular_holiday_bp >= 0),
    regular_holiday_rest_bp   INTEGER NOT NULL CHECK (regular_holiday_rest_bp >= 0),
    double_pay_bp             INTEGER NOT NULL CHECK (double_pay_bp >= 0),
    unworked_regular_bp       INTEGER NOT NULL CHECK (unworked_regular_bp >= 0),
    require_preceding_workday INTEGER NOT NULL CHECK (require_preceding_workday IN (0, 1)),
    paid_leave_qualifies      INTEGER NOT NULL CHECK (paid_leave_qualifies IN (0, 1)),
    unworked_special_bp       INTEGER NOT NULL CHECK (unworked_special_bp >= 0),
    unworked_no_work_bp       INTEGER NOT NULL CHECK (unworked_no_work_bp >= 0),
    ordinary_ot_bp            INTEGER NOT NULL CHECK (ordinary_ot_bp >= 0),
    premium_ot_bp             INTEGER NOT NULL CHECK (premium_ot_bp >= 0),
    night_extra_bp            INTEGER NOT NULL CHECK (night_extra_bp >= 0),
    night_start_minute        INTEGER NOT NULL CHECK (night_start_minute BETWEEN 0 AND 1439),
    night_end_minute          INTEGER NOT NULL CHECK (night_end_minute BETWEEN 0 AND 1439),
    half_day_minutes          INTEGER CHECK (half_day_minutes BETWEEN 1 AND standard_minutes),
    half_day_pay_bp           INTEGER CHECK (half_day_pay_bp >= 0),
    monthly_divisor_hundredths INTEGER CHECK (monthly_divisor_hundredths > 0),
    created_by                INTEGER REFERENCES users(id),
    created_utc               TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK ((half_day_minutes IS NULL) = (half_day_pay_bp IS NULL))
) STRICT;
CREATE INDEX rules_by_date ON pay_rules(effective_from DESC, id DESC);

INSERT INTO pay_rules (
    effective_from, standard_minutes,
    ordinary_bp, rest_bp, special_bp, special_rest_bp,
    regular_holiday_bp, regular_holiday_rest_bp, double_pay_bp,
    unworked_regular_bp, require_preceding_workday, paid_leave_qualifies,
    unworked_special_bp, unworked_no_work_bp,
    ordinary_ot_bp, premium_ot_bp, night_extra_bp, night_start_minute, night_end_minute
) VALUES (
    '0001-01-01', 480,
    10000, 13000, 13000, 15000,
    20000, 26000, 20000,
    10000, 1, 1,
    0, 0,
    12500, 13000, 1000, 1320, 360
);

-- Store mappings for attendance fields only. No original file, template, byte
-- array or serialized source row is needed for importing or diagnosing errors.
CREATE TABLE import_profiles (
    id               INTEGER PRIMARY KEY,
    name             TEXT NOT NULL COLLATE NOCASE UNIQUE CHECK (trim(name) <> ''),
    format           TEXT NOT NULL CHECK (format IN ('DAT', 'TXT', 'CSV', 'XLS', 'XLSX', 'MDB')),
    sheet_or_table   TEXT,
    delimiter        TEXT,
    header_rows      INTEGER NOT NULL DEFAULT 0 CHECK (header_rows >= 0),
    user_id_column   TEXT NOT NULL CHECK (trim(user_id_column) <> ''),
    timestamp_column TEXT NOT NULL CHECK (trim(timestamp_column) <> ''),
    time_column      TEXT,
    direction_column TEXT,
    timestamp_format TEXT,
    created_by       INTEGER NOT NULL REFERENCES users(id)
) STRICT;

CREATE TABLE import_batches (
    id              INTEGER PRIMARY KEY,
    profile_id      INTEGER REFERENCES import_profiles(id) ON DELETE SET NULL,
    file_name       TEXT NOT NULL CHECK (trim(file_name) <> ''),
    format          TEXT NOT NULL CHECK (format IN ('DAT', 'TXT', 'CSV', 'XLS', 'XLSX', 'MDB')),
    duplicate_count INTEGER NOT NULL DEFAULT 0 CHECK (duplicate_count >= 0),
    imported_by     INTEGER NOT NULL REFERENCES users(id),
    imported_utc    TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
) STRICT;

CREATE TABLE raw_punches (
    id                INTEGER PRIMARY KEY,
    batch_id          INTEGER NOT NULL REFERENCES import_batches(id),
    source_row        INTEGER NOT NULL CHECK (source_row > 0),
    employee_id       INTEGER NOT NULL REFERENCES employees(id),
    biometric_user_id TEXT NOT NULL CHECK (trim(biometric_user_id) <> ''),
    punched_at        TEXT NOT NULL CHECK (datetime(punched_at, '+0 seconds') IS punched_at),
    direction         TEXT NOT NULL DEFAULT 'Unknown' CHECK (direction IN ('In', 'Out', 'Unknown')),
    UNIQUE (biometric_user_id, punched_at),
    UNIQUE (batch_id, source_row)
) STRICT;
CREATE INDEX punches_by_employee ON raw_punches(employee_id, punched_at);

CREATE TABLE import_rejections (
    batch_id   INTEGER NOT NULL REFERENCES import_batches(id),
    source_row INTEGER NOT NULL CHECK (source_row > 0),
    error_code TEXT NOT NULL CHECK (trim(error_code) <> ''),
    PRIMARY KEY (batch_id, source_row)
) STRICT;

-- NULL department applies company-wide. A department entry takes precedence.
CREATE TABLE calendar_days (
    id            INTEGER PRIMARY KEY,
    work_date     TEXT NOT NULL CHECK (date(work_date, '+0 days') IS work_date),
    department_id INTEGER REFERENCES departments(id),
    day_type      TEXT NOT NULL CHECK (day_type IN
        ('Ordinary', 'Regular Holiday', 'Special Non-Working', 'Double Pay', 'No Work', 'Half Day')),
    description   TEXT,
    changed_by    INTEGER NOT NULL REFERENCES users(id),
    UNIQUE (work_date, department_id)
) STRICT;
CREATE UNIQUE INDEX calendar_company_day ON calendar_days(work_date) WHERE department_id IS NULL;

CREATE TABLE leave_days (
    employee_id INTEGER NOT NULL REFERENCES employees(id),
    work_date   TEXT NOT NULL CHECK (date(work_date, '+0 days') IS work_date),
    is_paid     INTEGER NOT NULL CHECK (is_paid IN (0, 1)),
    recorded_by INTEGER NOT NULL REFERENCES users(id),
    PRIMARY KEY (employee_id, work_date)
) STRICT;

-- Each correction records the replacement pair for one shift date. An explicit
-- reset returns to the original punches without deleting any earlier changes.
CREATE TABLE dtr_corrections (
    id            INTEGER PRIMARY KEY,
    employee_id   INTEGER NOT NULL REFERENCES employees(id),
    work_date     TEXT NOT NULL CHECK (date(work_date, '+0 days') IS work_date),
    time_in       TEXT CHECK (datetime(time_in, '+0 seconds') IS time_in),
    time_out      TEXT CHECK (datetime(time_out, '+0 seconds') IS time_out),
    use_original  INTEGER NOT NULL DEFAULT 0 CHECK (use_original IN (0, 1)),
    reason        TEXT NOT NULL CHECK (length(trim(reason, char(9,10,11,12,13,32,160))) > 0),
    corrected_by  INTEGER NOT NULL REFERENCES users(id),
    corrected_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CHECK (time_out > time_in),
    CHECK (use_original = 0 OR (time_in IS NULL AND time_out IS NULL)),
    UNIQUE (id, employee_id, work_date)
) STRICT;
CREATE INDEX corrections_by_day ON dtr_corrections(employee_id, work_date, id DESC);

CREATE TABLE payroll_periods (
    id            INTEGER PRIMARY KEY,
    starts_on     TEXT NOT NULL CHECK (date(starts_on, '+0 days') IS starts_on),
    ends_on       TEXT NOT NULL CHECK (date(ends_on, '+0 days') IS ends_on AND ends_on >= starts_on),
    finalized_utc TEXT CHECK (datetime(finalized_utc, '+0 seconds') IS finalized_utc),
    finalized_by  INTEGER REFERENCES users(id),
    CHECK ((finalized_by IS NULL) = (finalized_utc IS NULL)),
    UNIQUE (starts_on, ends_on)
) STRICT;

-- Snapshot the identifying text printed on each payslip. Pay items and days
-- belong to one employee in this period and become immutable on finalization.
CREATE TABLE payslips (
    period_id       INTEGER NOT NULL REFERENCES payroll_periods(id),
    employee_id     INTEGER NOT NULL REFERENCES employees(id),
    employee_no     TEXT NOT NULL,
    full_name       TEXT NOT NULL,
    department_name TEXT NOT NULL,
    position        TEXT NOT NULL,
    PRIMARY KEY (period_id, employee_id)
) STRICT;

CREATE TABLE daily_time_records (
    employee_id       INTEGER NOT NULL REFERENCES employees(id),
    work_date         TEXT NOT NULL CHECK (date(work_date, '+0 days') IS work_date),
    period_id         INTEGER,
    correction_id     INTEGER,
    wage_id           INTEGER,
    pay_rules_id      INTEGER NOT NULL REFERENCES pay_rules(id),
    day_type          TEXT NOT NULL CHECK (day_type IN
        ('Ordinary', 'Regular Holiday', 'Special Non-Working', 'Double Pay', 'No Work', 'Half Day')),
    is_rest_day       INTEGER NOT NULL CHECK (is_rest_day IN (0, 1)),
    holiday_qualified INTEGER CHECK (holiday_qualified IN (0, 1)),
    status            TEXT NOT NULL CHECK (status IN
        ('Present', 'Absent', 'Incomplete', 'Paid Leave', 'Unpaid Leave', 'Off')),
    time_in           TEXT CHECK (datetime(time_in, '+0 seconds') IS time_in),
    time_out          TEXT CHECK (datetime(time_out, '+0 seconds') IS time_out),
    worked_minutes    INTEGER NOT NULL DEFAULT 0 CHECK (worked_minutes >= 0),
    break_minutes     INTEGER NOT NULL DEFAULT 0 CHECK (break_minutes >= 0),
    late_minutes      INTEGER NOT NULL DEFAULT 0 CHECK (late_minutes >= 0),
    undertime_minutes INTEGER NOT NULL DEFAULT 0 CHECK (undertime_minutes >= 0),
    overtime_minutes  INTEGER NOT NULL DEFAULT 0 CHECK (overtime_minutes BETWEEN 0 AND worked_minutes),
    night_minutes     INTEGER NOT NULL DEFAULT 0 CHECK (night_minutes BETWEEN 0 AND worked_minutes),
    night_ot_minutes  INTEGER NOT NULL DEFAULT 0 CHECK (night_ot_minutes BETWEEN 0 AND min(night_minutes, overtime_minutes)),
    CHECK (time_out > time_in),
    CHECK (status <> 'Present' OR (time_in IS NOT NULL AND time_out IS NOT NULL)),
    CHECK (period_id IS NULL OR wage_id IS NOT NULL),
    PRIMARY KEY (employee_id, work_date),
    FOREIGN KEY (period_id, employee_id) REFERENCES payslips(period_id, employee_id),
    FOREIGN KEY (wage_id, employee_id) REFERENCES wage_history(id, employee_id),
    FOREIGN KEY (correction_id, employee_id, work_date) REFERENCES dtr_corrections(id, employee_id, work_date)
) STRICT;
CREATE INDEX dtr_by_period ON daily_time_records(period_id, employee_id);

CREATE TABLE cash_advances (
    id              INTEGER PRIMARY KEY,
    employee_id     INTEGER NOT NULL REFERENCES employees(id),
    issued_on       TEXT NOT NULL CHECK (date(issued_on, '+0 days') IS issued_on),
    amount_centavos INTEGER NOT NULL CHECK (amount_centavos > 0),
    issued_by       INTEGER NOT NULL REFERENCES users(id),
    UNIQUE (id, employee_id)
) STRICT;

-- All amounts are positive. Category determines the sign in payslip_totals.
CREATE TABLE payslip_lines (
    id              INTEGER PRIMARY KEY,
    period_id       INTEGER NOT NULL,
    employee_id     INTEGER NOT NULL,
    category        TEXT NOT NULL CHECK (category IN
        ('Basic', 'Holiday', 'Overtime', 'Night Differential', 'Allowance', 'Deduction', 'Advance Repayment')),
    description     TEXT NOT NULL CHECK (trim(description) <> ''),
    amount_centavos INTEGER NOT NULL CHECK (amount_centavos > 0),
    advance_id      INTEGER,
    CHECK ((category = 'Advance Repayment') = (advance_id IS NOT NULL)),
    FOREIGN KEY (period_id, employee_id) REFERENCES payslips(period_id, employee_id),
    FOREIGN KEY (advance_id, employee_id) REFERENCES cash_advances(id, employee_id)
) STRICT;
CREATE INDEX lines_by_slip ON payslip_lines(period_id, employee_id);
CREATE INDEX lines_by_advance ON payslip_lines(advance_id) WHERE advance_id IS NOT NULL;

CREATE VIEW payslip_totals AS
WITH totals AS (
    SELECT p.period_id, p.employee_id,
           sum(CASE WHEN l.category NOT IN ('Deduction', 'Advance Repayment') THEN l.amount_centavos ELSE 0 END) AS gross_centavos,
           sum(CASE WHEN l.category IN ('Deduction', 'Advance Repayment') THEN l.amount_centavos ELSE 0 END) AS deduction_centavos
    FROM payslips AS p LEFT JOIN payslip_lines AS l USING (period_id, employee_id)
    GROUP BY p.period_id, p.employee_id
)
SELECT *, gross_centavos - deduction_centavos AS net_centavos FROM totals;

CREATE TABLE audit_log (
    id           INTEGER PRIMARY KEY,
    occurred_utc TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
    actor_id     INTEGER REFERENCES users(id),
    action       TEXT NOT NULL CHECK (trim(action) <> ''),
    entity_type  TEXT NOT NULL CHECK (trim(entity_type) <> ''),
    entity_key   TEXT,
    summary      TEXT NOT NULL
) STRICT;
CREATE INDEX audit_by_entity ON audit_log(entity_type, entity_key, id);
CREATE INDEX audit_by_time ON audit_log(occurred_utc);

-- The application must supply the authenticated actor. These checks also
-- reject inactive accounts. Only the initial rule above has no actor.
CREATE TRIGGER wages_admin BEFORE INSERT ON wage_history
WHEN NOT EXISTS (SELECT 1 FROM users WHERE id = NEW.created_by AND role = 'Admin' AND is_active = 1)
BEGIN SELECT RAISE(ABORT, 'An active Admin must set the wage.'); END;

CREATE TRIGGER rules_admin BEFORE INSERT ON pay_rules
WHEN NOT EXISTS (SELECT 1 FROM users WHERE id = NEW.created_by AND role = 'Admin' AND is_active = 1)
BEGIN SELECT RAISE(ABORT, 'An active Admin must set pay rules.'); END;

CREATE TRIGGER wages_no_update BEFORE UPDATE ON wage_history
BEGIN SELECT RAISE(ABORT, 'Add a new wage version instead.'); END;
CREATE TRIGGER wages_no_delete BEFORE DELETE ON wage_history
BEGIN SELECT RAISE(ABORT, 'Wage history is permanent.'); END;
CREATE TRIGGER rules_no_update BEFORE UPDATE ON pay_rules
BEGIN SELECT RAISE(ABORT, 'Add a new pay rule version instead.'); END;
CREATE TRIGGER rules_no_delete BEFORE DELETE ON pay_rules
BEGIN SELECT RAISE(ABORT, 'Pay rule history is permanent.'); END;

CREATE TRIGGER punches_check_employee BEFORE INSERT ON raw_punches
WHEN NOT EXISTS (SELECT 1 FROM employees WHERE id = NEW.employee_id AND biometric_user_id = NEW.biometric_user_id)
BEGIN SELECT RAISE(ABORT, 'The biometric user ID does not match the employee.'); END;
CREATE TRIGGER punches_no_update BEFORE UPDATE ON raw_punches
BEGIN SELECT RAISE(ABORT, 'Raw punches cannot be edited.'); END;
CREATE TRIGGER punches_no_delete BEFORE DELETE ON raw_punches
BEGIN SELECT RAISE(ABORT, 'Raw punches cannot be deleted.'); END;
CREATE TRIGGER corrections_no_update BEFORE UPDATE ON dtr_corrections
BEGIN SELECT RAISE(ABORT, 'Add a new correction instead.'); END;
CREATE TRIGGER corrections_no_delete BEFORE DELETE ON dtr_corrections
BEGIN SELECT RAISE(ABORT, 'Correction history is permanent.'); END;
CREATE TRIGGER audit_no_update BEFORE UPDATE ON audit_log
BEGIN SELECT RAISE(ABORT, 'Audit entries cannot be edited.'); END;
CREATE TRIGGER audit_no_delete BEFORE DELETE ON audit_log
BEGIN SELECT RAISE(ABORT, 'Audit entries cannot be deleted.'); END;

-- Lock both sides of an update so rows cannot be moved in or out of a
-- finalized period. Dates cannot shift out from under an existing payslip.
CREATE TRIGGER periods_no_update BEFORE UPDATE ON payroll_periods
WHEN OLD.finalized_utc IS NOT NULL
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER periods_no_delete BEFORE DELETE ON payroll_periods
WHEN OLD.finalized_utc IS NOT NULL
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER periods_keep_dates BEFORE UPDATE OF starts_on, ends_on ON payroll_periods
WHEN (NEW.starts_on <> OLD.starts_on OR NEW.ends_on <> OLD.ends_on)
     AND EXISTS (SELECT 1 FROM payslips WHERE period_id = OLD.id)
BEGIN SELECT RAISE(ABORT, 'Remove draft payslips before changing cutoff dates.'); END;

CREATE VIEW finalized_periods AS
SELECT id AS period_id, starts_on, ends_on FROM payroll_periods WHERE finalized_utc IS NOT NULL;

CREATE VIEW finalized_employee_periods AS
SELECT employee_id, period_id, starts_on, ends_on
FROM payslips JOIN finalized_periods USING (period_id);

-- Every existing day for a paid employee must be linked to the cutoff
-- before it can be locked. This includes days calculated before payroll.
CREATE TRIGGER periods_require_linked_days BEFORE UPDATE OF finalized_utc ON payroll_periods
WHEN NEW.finalized_utc IS NOT NULL AND EXISTS (
    SELECT 1 FROM payslips AS p JOIN daily_time_records AS d USING (employee_id)
    WHERE p.period_id = OLD.id AND d.work_date BETWEEN NEW.starts_on AND NEW.ends_on
      AND d.period_id IS NOT NEW.id)
BEGIN SELECT RAISE(ABORT, 'Link all DTR entries to this cutoff before finalizing.'); END;

CREATE TRIGGER slips_lock_insert BEFORE INSERT ON payslips
WHEN NEW.period_id IN (SELECT period_id FROM finalized_periods)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER slips_lock_update BEFORE UPDATE ON payslips
WHEN EXISTS (SELECT 1 FROM finalized_periods WHERE period_id IN (OLD.period_id, NEW.period_id))
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER slips_lock_delete BEFORE DELETE ON payslips
WHEN OLD.period_id IN (SELECT period_id FROM finalized_periods)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;

CREATE TRIGGER lines_lock_insert BEFORE INSERT ON payslip_lines
WHEN NEW.period_id IN (SELECT period_id FROM finalized_periods)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER lines_lock_update BEFORE UPDATE ON payslip_lines
WHEN EXISTS (SELECT 1 FROM finalized_periods WHERE period_id IN (OLD.period_id, NEW.period_id))
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER lines_lock_delete BEFORE DELETE ON payslip_lines
WHEN OLD.period_id IN (SELECT period_id FROM finalized_periods)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;

CREATE TRIGGER dtr_check_insert BEFORE INSERT ON daily_time_records
WHEN EXISTS (SELECT 1 FROM finalized_employee_periods
             WHERE employee_id = NEW.employee_id AND NEW.work_date BETWEEN starts_on AND ends_on)
    OR (NEW.period_id IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM payroll_periods WHERE id = NEW.period_id
        AND finalized_utc IS NULL AND NEW.work_date BETWEEN starts_on AND ends_on))
BEGIN SELECT RAISE(ABORT, 'Choose an open period containing the work date.'); END;
CREATE TRIGGER dtr_check_update BEFORE UPDATE ON daily_time_records
WHEN OLD.period_id IN (SELECT period_id FROM finalized_periods)
    OR EXISTS (SELECT 1 FROM finalized_employee_periods
               WHERE employee_id = NEW.employee_id AND NEW.work_date BETWEEN starts_on AND ends_on)
    OR (NEW.period_id IS NOT NULL AND NOT EXISTS (
        SELECT 1 FROM payroll_periods WHERE id = NEW.period_id
        AND finalized_utc IS NULL AND NEW.work_date BETWEEN starts_on AND ends_on))
BEGIN SELECT RAISE(ABORT, 'The DTR is finalized or outside the selected cutoff.'); END;
CREATE TRIGGER dtr_lock_delete BEFORE DELETE ON daily_time_records
WHEN OLD.period_id IN (SELECT period_id FROM finalized_periods)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER corrections_lock_insert BEFORE INSERT ON dtr_corrections
WHEN EXISTS (
    SELECT 1 FROM finalized_employee_periods
    WHERE employee_id = NEW.employee_id AND NEW.work_date BETWEEN starts_on AND ends_on)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;

CREATE TRIGGER leave_lock_insert BEFORE INSERT ON leave_days
WHEN EXISTS (SELECT 1 FROM finalized_employee_periods
             WHERE employee_id = NEW.employee_id AND NEW.work_date BETWEEN starts_on AND ends_on)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER leave_lock_update BEFORE UPDATE ON leave_days
WHEN EXISTS (SELECT 1 FROM finalized_employee_periods
             WHERE (employee_id = OLD.employee_id AND OLD.work_date BETWEEN starts_on AND ends_on)
                OR (employee_id = NEW.employee_id AND NEW.work_date BETWEEN starts_on AND ends_on))
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;
CREATE TRIGGER leave_lock_delete BEFORE DELETE ON leave_days
WHEN EXISTS (SELECT 1 FROM finalized_employee_periods
             WHERE employee_id = OLD.employee_id AND OLD.work_date BETWEEN starts_on AND ends_on)
BEGIN SELECT RAISE(ABORT, 'The payroll period is finalized.'); END;

CREATE TRIGGER advances_lock_update BEFORE UPDATE ON cash_advances
WHEN EXISTS (SELECT 1 FROM payslip_lines JOIN finalized_periods USING (period_id) WHERE advance_id = OLD.id)
BEGIN SELECT RAISE(ABORT, 'This advance has finalized repayments.'); END;
CREATE TRIGGER advances_check_balance BEFORE UPDATE OF amount_centavos ON cash_advances
WHEN NEW.amount_centavos < (SELECT sum(amount_centavos) FROM payslip_lines WHERE advance_id = OLD.id)
BEGIN SELECT RAISE(ABORT, 'The advance cannot be less than its repayments.'); END;
CREATE TRIGGER repayments_check_insert AFTER INSERT ON payslip_lines
WHEN NEW.advance_id IS NOT NULL AND
    (SELECT sum(amount_centavos) FROM payslip_lines WHERE advance_id = NEW.advance_id) >
    (SELECT amount_centavos FROM cash_advances WHERE id = NEW.advance_id)
BEGIN SELECT RAISE(ABORT, 'Repayment exceeds the outstanding advance.'); END;
CREATE TRIGGER repayments_check_update AFTER UPDATE ON payslip_lines
WHEN NEW.advance_id IS NOT NULL AND
    (SELECT sum(amount_centavos) FROM payslip_lines WHERE advance_id = NEW.advance_id) >
    (SELECT amount_centavos FROM cash_advances WHERE id = NEW.advance_id)
BEGIN SELECT RAISE(ABORT, 'Repayment exceeds the outstanding advance.'); END;

PRAGMA application_id = 0x41445452; -- ADTR
PRAGMA user_version = 1;
