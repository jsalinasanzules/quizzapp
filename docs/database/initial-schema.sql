CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Profiles" (
        "Id" uuid NOT NULL,
        "SupabaseUserId" uuid NOT NULL,
        "Email" character varying(320) NOT NULL,
        "DisplayName" character varying(100) NOT NULL,
        "Role" character varying(20) NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_Profiles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Quizzes" (
        "Id" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Description" character varying(2000),
        "CreatorId" uuid NOT NULL,
        "IsPublished" boolean NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "UpdatedAtUtc" timestamp with time zone NOT NULL,
        CONSTRAINT "PK_Quizzes" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Quizzes_Profiles_CreatorId" FOREIGN KEY ("CreatorId") REFERENCES "Profiles" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Attempts" (
        "Id" uuid NOT NULL,
        "QuizId" uuid NOT NULL,
        "ParticipantId" uuid NOT NULL,
        "Status" character varying(20) NOT NULL,
        "StartedAtUtc" timestamp with time zone NOT NULL,
        "CompletedAtUtc" timestamp with time zone,
        "Score" integer NOT NULL,
        "MaxScore" integer NOT NULL,
        "Percentage" numeric(5,2) NOT NULL,
        "PerformanceMessage" character varying(500),
        CONSTRAINT "PK_Attempts" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Attempts_Profiles_ParticipantId" FOREIGN KEY ("ParticipantId") REFERENCES "Profiles" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Attempts_Quizzes_QuizId" FOREIGN KEY ("QuizId") REFERENCES "Quizzes" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Questions" (
        "Id" uuid NOT NULL,
        "QuizId" uuid NOT NULL,
        "Text" character varying(1000) NOT NULL,
        "Order" integer NOT NULL,
        "Explanation" character varying(2000),
        CONSTRAINT "PK_Questions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Questions_Quizzes_QuizId" FOREIGN KEY ("QuizId") REFERENCES "Quizzes" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Notifications" (
        "Id" uuid NOT NULL,
        "AttemptId" uuid NOT NULL,
        "RecipientEmail" character varying(320) NOT NULL,
        "Subject" character varying(300) NOT NULL,
        "Body" character varying(4000) NOT NULL,
        "Status" character varying(20) NOT NULL,
        "CreatedAtUtc" timestamp with time zone NOT NULL,
        "ProcessedAtUtc" timestamp with time zone,
        "ErrorMessage" character varying(2000),
        CONSTRAINT "PK_Notifications" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Notifications_Attempts_AttemptId" FOREIGN KEY ("AttemptId") REFERENCES "Attempts" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "Options" (
        "Id" uuid NOT NULL,
        "QuestionId" uuid NOT NULL,
        "Text" character varying(500) NOT NULL,
        "IsCorrect" boolean NOT NULL,
        "Order" integer NOT NULL,
        CONSTRAINT "PK_Options" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Options_Questions_QuestionId" FOREIGN KEY ("QuestionId") REFERENCES "Questions" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE TABLE "AttemptAnswers" (
        "Id" uuid NOT NULL,
        "AttemptId" uuid NOT NULL,
        "QuestionId" uuid NOT NULL,
        "SelectedOptionId" uuid,
        "IsCorrect" boolean NOT NULL,
        CONSTRAINT "PK_AttemptAnswers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_AttemptAnswers_Attempts_AttemptId" FOREIGN KEY ("AttemptId") REFERENCES "Attempts" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_AttemptAnswers_Options_SelectedOptionId" FOREIGN KEY ("SelectedOptionId") REFERENCES "Options" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_AttemptAnswers_Questions_QuestionId" FOREIGN KEY ("QuestionId") REFERENCES "Questions" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_AttemptAnswers_AttemptId_QuestionId" ON "AttemptAnswers" ("AttemptId", "QuestionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_AttemptAnswers_QuestionId" ON "AttemptAnswers" ("QuestionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_AttemptAnswers_SelectedOptionId" ON "AttemptAnswers" ("SelectedOptionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_Attempts_ParticipantId_StartedAtUtc" ON "Attempts" ("ParticipantId", "StartedAtUtc");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_Attempts_QuizId" ON "Attempts" ("QuizId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Notifications_AttemptId" ON "Notifications" ("AttemptId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_Notifications_Status_CreatedAtUtc" ON "Notifications" ("Status", "CreatedAtUtc");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Options_QuestionId_Order" ON "Options" ("QuestionId", "Order");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Profiles_SupabaseUserId" ON "Profiles" ("SupabaseUserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Questions_QuizId_Order" ON "Questions" ("QuizId", "Order");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    CREATE INDEX "IX_Quizzes_CreatorId" ON "Quizzes" ("CreatorId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261127204116_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261127204116_InitialCreate', '10.0.15');
    END IF;
END $EF$;
COMMIT;

