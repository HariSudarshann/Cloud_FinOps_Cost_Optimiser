CREATE DATABASE FinOpsDb;
GO

USE FinOpsDb;
GO

-- Prevent cached identity values from causing 1,000-ID jumps after a restart.
-- Existing databases must also have their identity counters reseeded separately.
ALTER DATABASE SCOPED CONFIGURATION SET IDENTITY_CACHE = OFF;
GO

CREATE TABLE cloud_account (
    account_id   INT IDENTITY(1,1) PRIMARY KEY,
    account_name NVARCHAR(100) NOT NULL UNIQUE,
    provider     NVARCHAR(20)  NOT NULL CHECK (provider IN ('AWS', 'Azure', 'GCP')),
    created_at   DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);

CREATE TABLE team (
    team_id    INT IDENTITY(1,1) PRIMARY KEY,
    team_name  NVARCHAR(100) NOT NULL UNIQUE,
    owner_name NVARCHAR(100) NOT NULL
);

-- A tag is a key/value pair. Tags with a team_id allocate costs to that team (FR3).
CREATE TABLE tag (
    tag_id    INT IDENTITY(1,1) PRIMARY KEY,
    tag_key   NVARCHAR(50)  NOT NULL,
    tag_value NVARCHAR(100) NOT NULL,
    team_id   INT NULL REFERENCES team(team_id),
    CONSTRAINT uq_tag_key_value UNIQUE (tag_key, tag_value)
);

CREATE TABLE resource (
    resource_id          INT IDENTITY(1,1) PRIMARY KEY,
    account_id           INT NOT NULL REFERENCES cloud_account(account_id),
    provider_resource_id NVARCHAR(100) NOT NULL,
    resource_name        NVARCHAR(100) NOT NULL,
    resource_type        NVARCHAR(50)  NOT NULL,
    CONSTRAINT uq_resource_per_account UNIQUE (account_id, provider_resource_id)
);

-- Junction table: many-to-many between resource and tag.
CREATE TABLE resource_tag (
    resource_id INT NOT NULL REFERENCES resource(resource_id),
    tag_id      INT NOT NULL REFERENCES tag(tag_id),
    CONSTRAINT pk_resource_tag PRIMARY KEY (resource_id, tag_id)
);


CREATE TABLE daily_cost_record (
    record_id           INT IDENTITY(1,1) PRIMARY KEY,
    resource_id         INT NOT NULL REFERENCES resource(resource_id),
    record_date         DATE NOT NULL,
    cost_amount         DECIMAL(12,2) NOT NULL CHECK (cost_amount >= 0),
    avg_utilisation_pct DECIMAL(5,2)  NOT NULL CHECK (avg_utilisation_pct BETWEEN 0 AND 100),
    CONSTRAINT uq_cost_resource_day UNIQUE (resource_id, record_date)   -- BR1
);

CREATE TABLE budget (
    budget_id    INT IDENTITY(1,1) PRIMARY KEY,
    team_id      INT NOT NULL REFERENCES team(team_id),
    budget_month DATE NOT NULL CHECK (DAY(budget_month) = 1),          -- first day of month
    amount       DECIMAL(12,2) NOT NULL CHECK (amount > 0),
    CONSTRAINT uq_budget_team_month UNIQUE (team_id, budget_month)
);


CREATE TABLE alert (
    alert_id      INT IDENTITY(1,1) PRIMARY KEY,
    budget_id     INT NOT NULL REFERENCES budget(budget_id),
    threshold_pct DECIMAL(5,2) NOT NULL,
    consumed_pct  DECIMAL(6,2) NOT NULL,
    raised_at     DATETIME2    NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT uq_alert_threshold UNIQUE (budget_id, threshold_pct)    -- BR3
);


CREATE TABLE recommendation (
    recommendation_id INT IDENTITY(1,1) PRIMARY KEY,
    resource_id       INT NOT NULL REFERENCES resource(resource_id),
    reason            NVARCHAR(255) NOT NULL,
    status            NVARCHAR(20)  NOT NULL DEFAULT 'Open'
                      CHECK (status IN ('Open', 'Accepted', 'Applied', 'Rejected')),
    estimated_saving  DECIMAL(12,2) NOT NULL CHECK (estimated_saving >= 0),
    realised_saving   DECIMAL(12,2) NOT NULL DEFAULT 0 CHECK (realised_saving >= 0),
    created_at        DATETIME2     NOT NULL DEFAULT SYSDATETIME()
);
GO

INSERT INTO cloud_account (account_name, provider) VALUES
 ('AWS-Prod', 'AWS'),
 ('AWS-Dev', 'AWS'),
 ('Azure-Analytics', 'Azure'),
 ('GCP-Platform', 'GCP'),
 ('AWS-Sandbox', 'AWS');


 INSERT INTO team (team_name, owner_name) VALUES
 ('Payments', 'Asha Rao'),
 ('Analytics', 'Ravi Kumar'),
 ('Web', 'Meera Nair'),
 ('Data Science', 'Karthik Subramanian'),
 ('Platform', 'Divya Menon');

 
-- Tags 1-5 are team tags, tags 6-7 are environment tags (no team).
INSERT INTO tag (tag_key, tag_value, team_id) VALUES
 ('team', 'Payments', 1),
 ('team', 'Analytics', 2),
 ('team', 'Web', 3),
 ('team', 'Data Science', 4),
 ('team', 'Platform', 5),
 ('env', 'prod', NULL),
 ('env', 'dev', NULL);



 INSERT INTO resource (account_id, provider_resource_id, resource_name, resource_type) VALUES
 (1, 'i-0web01', 'web-api-prod', 'EC2 instance'),         
 (1, 'i-0pay02', 'payments-db', 'RDS instance'),           
 (2, 'i-0ana03', 'analytics-batch', 'EC2 instance'),       
 (3, 'vm-ds04', 'ds-notebook-vm', 'Virtual machine'),      
 (1, 'i-0leg05', 'legacy-report-server', 'EC2 instance'),  
 (4, 'gke-plt06', 'platform-cluster', 'Kubernetes cluster'); 

INSERT INTO resource_tag (resource_id, tag_id) VALUES
 (1, 3), (1, 6),
 (2, 1), (2, 6),
 (3, 2), (3, 7),
 (4, 4),
 (5, 7),          -- no team tag, so BR2 applies
 (6, 5), (6, 6);


 -- 18 cost rows: 6 resources x 3 days
INSERT INTO daily_cost_record (resource_id, record_date, cost_amount, avg_utilisation_pct) VALUES
 (1, '2026-12-01', 120.50, 62.00), (1, '2026-12-02', 118.00, 58.50), (1, '2026-12-03', 131.25, 64.10),
 (2, '2026-12-01',  85.00, 71.20), (2, '2026-12-02',  90.40, 73.80), (2, '2026-12-03',  88.10, 69.50),
 (3, '2026-12-01',  40.00, 12.00), (3, '2026-12-02',  42.75,  9.50), (3, '2026-12-03',  39.90, 11.20),
 (4, '2026-12-01', 210.00, 45.00), (4, '2026-12-02', 225.60, 48.20), (4, '2026-12-03', 198.30, 41.00),
 (5, '2026-12-01',  64.20,  4.50), (5, '2026-12-02',  64.20,  3.80), (5, '2026-12-03',  61.00,  5.10),
 (6, '2026-12-01', 310.00, 78.00), (6, '2026-12-02', 305.50, 81.20), (6, '2026-12-03', 322.75, 79.60);

 -- Budget IDs: 1 Payments, 2 Analytics, 3 Web, 4 Data Science, 5 Platform
INSERT INTO budget (team_id, budget_month, amount) VALUES
 (1, '2026-12-01', 2000.00),
 (2, '2026-12-01',  800.00),
 (3, '2026-12-01', 1500.00),
 (4, '2026-12-01', 2500.00),
 (5, '2026-12-01', 1000.00);


 -- Platform has spent 938.25 of 1000 (93.83%), so an alert was raised earlier.
INSERT INTO alert (budget_id, threshold_pct, consumed_pct, raised_at) VALUES
 (5, 80.00, 93.83, '2026-12-03 18:00:00');


 
INSERT INTO recommendation (resource_id, reason, status, estimated_saving, realised_saving) VALUES
 (5, 'Stop idle sandbox legacy report server',  'Applied',  1500.00, 1450.00),
 (3, 'Downsize low-utilisation batch VM',       'Accepted',  600.00,    0.00),
 (6, 'Right-size platform node pool',           'Open',     2500.00,    0.00),
 (2, 'Move payments DB to a smaller class',     'Rejected',  400.00,    0.00),
 (1, 'Remove unused web autoscaling floor',     'Applied',   300.00,  280.00);
GO






-- View supporting the reports. Each cost row gets one team, or 'Unallocated' when
-- the resource has no team tag (BR2). TOP (1) prevents double counting if a
-- resource has more than one team tag.
CREATE OR ALTER VIEW dbo.vw_resource_daily_cost AS
SELECT r.resource_id,
       r.resource_name,
       a.account_name,
       COALESCE(t.team_name, N'Unallocated') AS team_name,
       c.record_date,
       c.cost_amount,
       c.avg_utilisation_pct
FROM daily_cost_record AS c
JOIN resource AS r        ON r.resource_id = c.resource_id
JOIN cloud_account AS a   ON a.account_id = r.account_id
OUTER APPLY (
    SELECT TOP (1) tm.team_name
    FROM resource_tag AS rt
    JOIN tag AS tg  ON tg.tag_id = rt.tag_id
    JOIN team AS tm ON tm.team_id = tg.team_id
    WHERE rt.resource_id = r.resource_id
    ORDER BY tm.team_id
) AS t;
GO

-- Transaction: save a cost record and raise a budget alert (FR2 + FR4) together.
-- Either both changes are committed or neither is.
DECLARE @resource_id INT          = 2;
DECLARE @record_date DATE         = '2026-12-04';
DECLARE @cost        DECIMAL(12,2) = 1600.00;
DECLARE @util        DECIMAL(5,2)  = 70.00;
DECLARE @team_name   NVARCHAR(100) = N'Payments';
DECLARE @month       DATE         = '2026-12-01';

DECLARE @budget_id     INT;
DECLARE @budget_amount DECIMAL(12,2);
DECLARE @mtd           DECIMAL(12,2);
DECLARE @consumed      DECIMAL(6,2);

BEGIN TRY
    BEGIN TRANSACTION;

        INSERT INTO daily_cost_record (resource_id, record_date, cost_amount, avg_utilisation_pct)
        VALUES (@resource_id, @record_date, @cost, @util);   -- BR1 enforced by UNIQUE

        SELECT @budget_id = b.budget_id, @budget_amount = b.amount
        FROM budget AS b
        JOIN team AS t ON t.team_id = b.team_id
        WHERE t.team_name = @team_name AND b.budget_month = @month;

        IF @budget_id IS NULL
            THROW 50001, 'No budget is defined for this team and month.', 1;

        SELECT @mtd = SUM(cost_amount)
        FROM dbo.vw_resource_daily_cost
        WHERE team_name = @team_name
          AND record_date BETWEEN @month AND @record_date;

        SET @consumed = @mtd * 100.0 / @budget_amount;

        -- BR3: one alert per threshold per budget (also enforced by UNIQUE)
        IF @consumed >= 80.00
           AND NOT EXISTS (SELECT 1 FROM alert WHERE budget_id = @budget_id AND threshold_pct = 80.00)
            INSERT INTO alert (budget_id, threshold_pct, consumed_pct)
            VALUES (@budget_id, 80.00, @consumed);

    COMMIT TRANSACTION;
    PRINT 'Cost record saved. Team consumed ' + CAST(@consumed AS VARCHAR(10)) + '% of budget.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'Transaction rolled back: ' + ERROR_MESSAGE();
END CATCH;
GO


-- Reports 

-- R1: Month-to-date cost per team
DECLARE @report_date DATE = '2026-12-03';

SELECT team_name,
       SUM(cost_amount) AS month_to_date_cost
FROM dbo.vw_resource_daily_cost
WHERE record_date BETWEEN DATEFROMPARTS(YEAR(@report_date), MONTH(@report_date), 1) AND @report_date
GROUP BY team_name
ORDER BY month_to_date_cost DESC;
GO

-- R2: Ten most expensive resources (all dates in the sample)
SELECT TOP (10)
       resource_name,
       account_name,
       team_name,
       SUM(cost_amount)                    AS total_cost,
       AVG(avg_utilisation_pct)            AS avg_utilisation_pct
FROM dbo.vw_resource_daily_cost
GROUP BY resource_name, account_name, team_name
ORDER BY total_cost DESC;
GO

-- R3: Savings identified versus savings realised
SELECT SUM(CASE WHEN status <> 'Rejected' THEN estimated_saving ELSE 0 END) AS savings_identified,
       SUM(CASE WHEN status = 'Applied'   THEN realised_saving  ELSE 0 END) AS savings_realised
FROM recommendation;

-- R3 detail: breakdown by recommendation status
SELECT status,
       COUNT(*)              AS recommendations,
       SUM(estimated_saving) AS estimated_saving,
       SUM(realised_saving)  AS realised_saving
FROM recommendation
GROUP BY status
ORDER BY status;
GO
