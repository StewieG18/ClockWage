-- Existing adjustment rows stay manual. A company activates the new rules
-- from a full contribution month, without changing historical totals.
ALTER TABLE payslip_lines ADD COLUMN automatic INTEGER NOT NULL DEFAULT 0 CHECK(automatic IN (0,1));
ALTER TABLE payslip_lines ADD COLUMN supplementary INTEGER NOT NULL DEFAULT 0 CHECK(supplementary IN (0,1) AND (supplementary=0 OR category='Allowance'));
ALTER TABLE payslip_lines ADD COLUMN exempt_tax INTEGER NOT NULL DEFAULT 0 CHECK(exempt_tax IN (0,1) AND (exempt_tax=0 OR category='Allowance'));
ALTER TABLE payslip_lines ADD COLUMN exempt_sss INTEGER NOT NULL DEFAULT 0 CHECK(exempt_sss IN (0,1) AND (exempt_sss=0 OR category='Allowance'));

-- A tax refund is a credit against deductions. Existing positive-amount
-- constraints remain in force and manual allowances retain their meaning.
DROP VIEW payslip_totals;
CREATE VIEW payslip_totals AS
WITH totals AS (
    SELECT p.period_id,p.employee_id,
        sum(CASE WHEN l.category NOT IN ('Deduction','Advance Repayment') AND l.automatic=0
            THEN l.amount_centavos ELSE 0 END) AS gross_centavos,
        sum(CASE WHEN l.category IN ('Deduction','Advance Repayment') THEN l.amount_centavos
            WHEN l.automatic=1 AND l.category='Allowance' THEN -l.amount_centavos ELSE 0 END) AS deduction_centavos
    FROM payslips p LEFT JOIN payslip_lines l USING (period_id,employee_id)
    GROUP BY p.period_id,p.employee_id
)
SELECT *, gross_centavos-deduction_centavos AS net_centavos FROM totals;

CREATE TABLE statutory_policies (
    id INTEGER PRIMARY KEY,
    effective_month TEXT NOT NULL,
    frequency TEXT NOT NULL CHECK(frequency IN ('Daily','Weekly','SemiMonthly','Monthly')),
    days_per_year INTEGER NOT NULL CHECK(days_per_year BETWEEN 1 AND 366),
    split_fixed INTEGER NOT NULL CHECK(split_fixed IN (0,1)),
    december_close INTEGER NOT NULL CHECK(december_close BETWEEN 1 AND 31),
    created_by INTEGER NOT NULL REFERENCES users(id)
) STRICT;
CREATE INDEX policy_dates ON statutory_policies(effective_month, id);

CREATE TABLE statutory_profiles (
    id INTEGER PRIMARY KEY,
    employee_id INTEGER NOT NULL REFERENCES employees(id),
    effective_month TEXT NOT NULL,
    sss INTEGER NOT NULL CHECK(sss IN (0,1)),
    philhealth INTEGER NOT NULL CHECK(philhealth IN (0,1)),
    pagibig INTEGER NOT NULL CHECK(pagibig IN (0,1)),
    income_tax INTEGER NOT NULL CHECK(income_tax IN (0,1)),
    minimum_wage INTEGER NOT NULL CHECK(minimum_wage IN (0,1)),
    monthly_basic_centavos INTEGER CHECK(monthly_basic_centavos>0),
    fund_salary_centavos INTEGER CHECK(fund_salary_centavos>0),
    opening_taxable_centavos INTEGER NOT NULL CHECK(opening_taxable_centavos>=0),
    opening_tax_centavos INTEGER NOT NULL CHECK(opening_tax_centavos>=0),
    opening_periods INTEGER NOT NULL CHECK(opening_periods BETWEEN 0 AND 366),
    final_pay TEXT,
    created_by INTEGER NOT NULL REFERENCES users(id)
) STRICT;
CREATE INDEX profile_dates ON statutory_profiles(employee_id,effective_month,id);

CREATE TABLE statutory_results (
    period_id INTEGER NOT NULL,
    employee_id INTEGER NOT NULL,
    policy_id INTEGER NOT NULL REFERENCES statutory_policies(id),
    profile_id INTEGER REFERENCES statutory_profiles(id),
    compensation_centavos INTEGER NOT NULL,
    month_compensation_centavos INTEGER NOT NULL,
    salary_credit_centavos INTEGER NOT NULL,
    basic_centavos INTEGER NOT NULL,
    fund_salary_centavos INTEGER NOT NULL,
    sss_centavos INTEGER NOT NULL,
    health_centavos INTEGER NOT NULL,
    fund_centavos INTEGER NOT NULL,
    employer_sss_centavos INTEGER NOT NULL,
    employer_ec_centavos INTEGER NOT NULL,
    employer_health_centavos INTEGER NOT NULL,
    employer_fund_centavos INTEGER NOT NULL,
    taxable_centavos INTEGER NOT NULL,
    ytd_taxable_centavos INTEGER NOT NULL,
    prior_tax_centavos INTEGER NOT NULL,
    tax_centavos INTEGER NOT NULL,
    method TEXT NOT NULL,
    PRIMARY KEY(period_id,employee_id),
    FOREIGN KEY(period_id,employee_id) REFERENCES payslips(period_id,employee_id)
) STRICT;
CREATE INDEX results_by_employee ON statutory_results(employee_id,period_id);

CREATE TRIGGER statutory_seal BEFORE INSERT ON statutory_results
WHEN EXISTS (SELECT 1 FROM finalized_periods WHERE period_id=NEW.period_id)
BEGIN SELECT RAISE(ABORT,'Finalized statutory amounts cannot be changed.'); END;
CREATE TRIGGER statutory_results_no_update BEFORE UPDATE ON statutory_results
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
CREATE TRIGGER statutory_results_no_delete BEFORE DELETE ON statutory_results
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
CREATE TRIGGER statutory_policies_no_update BEFORE UPDATE ON statutory_policies
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
CREATE TRIGGER statutory_policies_no_delete BEFORE DELETE ON statutory_policies
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
CREATE TRIGGER statutory_profiles_no_update BEFORE UPDATE ON statutory_profiles
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
CREATE TRIGGER statutory_profiles_no_delete BEFORE DELETE ON statutory_profiles
BEGIN SELECT RAISE(ABORT,'Statutory records are append only.'); END;
PRAGMA user_version=2;
