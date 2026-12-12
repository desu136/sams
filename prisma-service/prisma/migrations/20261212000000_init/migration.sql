-- CreateTable
CREATE TABLE `Colleges` (
    `CollegeId` INTEGER NOT NULL AUTO_INCREMENT,
    `CollegeCode` VARCHAR(20) NOT NULL,
    `CollegeName` VARCHAR(150) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    UNIQUE INDEX `UQ_Colleges_CollegeCode`(`CollegeCode`),
    PRIMARY KEY (`CollegeId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Departments` (
    `DepartmentId` INTEGER NOT NULL AUTO_INCREMENT,
    `CollegeId` INTEGER NOT NULL,
    `DepartmentCode` VARCHAR(20) NOT NULL,
    `DepartmentName` VARCHAR(150) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_Departments_CollegeId`(`CollegeId`),
    UNIQUE INDEX `UQ_Departments_College_Code`(`CollegeId`, `DepartmentCode`),
    PRIMARY KEY (`DepartmentId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Users` (
    `UserId` INTEGER NOT NULL AUTO_INCREMENT,
    `FirstName` VARCHAR(50) NOT NULL,
    `MiddleName` VARCHAR(50) NULL,
    `LastName` VARCHAR(50) NOT NULL,
    `Email` VARCHAR(150) NOT NULL,
    `PhoneNumber` VARCHAR(20) NULL,
    `PasswordHash` VARCHAR(255) NOT NULL,
    `DepartmentId` INTEGER NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),
    `UpdatedAt` DATETIME(0) NULL,

    UNIQUE INDEX `UQ_Users_Email`(`Email`),
    INDEX `IX_Users_DepartmentId`(`DepartmentId`),
    PRIMARY KEY (`UserId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Roles` (
    `RoleId` INTEGER NOT NULL AUTO_INCREMENT,
    `RoleName` VARCHAR(50) NOT NULL,

    UNIQUE INDEX `UQ_Roles_RoleName`(`RoleName`),
    PRIMARY KEY (`RoleId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `UserRoles` (
    `UserId` INTEGER NOT NULL,
    `RoleId` INTEGER NOT NULL,
    `AssignedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_UserRoles_RoleId`(`RoleId`),
    PRIMARY KEY (`UserId`, `RoleId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `AcademicYears` (
    `AcademicYearId` INTEGER NOT NULL AUTO_INCREMENT,
    `YearName` VARCHAR(20) NOT NULL,
    `StartDate` DATE NOT NULL,
    `EndDate` DATE NOT NULL,
    `IsCurrent` BOOLEAN NOT NULL DEFAULT false,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    UNIQUE INDEX `UQ_AcademicYears_YearName`(`YearName`),
    PRIMARY KEY (`AcademicYearId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Semesters` (
    `SemesterId` INTEGER NOT NULL AUTO_INCREMENT,
    `AcademicYearId` INTEGER NOT NULL,
    `DepartmentId` INTEGER NOT NULL,
    `SemesterName` VARCHAR(30) NOT NULL,
    `StartDate` DATE NOT NULL,
    `EndDate` DATE NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    INDEX `IX_Semesters_AcademicYearId`(`AcademicYearId`),
    INDEX `IX_Semesters_DepartmentId`(`DepartmentId`),
    UNIQUE INDEX `UQ_Semesters_Year_Dept_Name`(`AcademicYearId`, `DepartmentId`, `SemesterName`),
    PRIMARY KEY (`SemesterId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Batches` (
    `BatchId` INTEGER NOT NULL AUTO_INCREMENT,
    `DepartmentId` INTEGER NOT NULL,
    `AcademicYearId` INTEGER NOT NULL,
    `BatchName` VARCHAR(50) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_Batches_DepartmentId`(`DepartmentId`),
    INDEX `IX_Batches_AcademicYearId`(`AcademicYearId`),
    UNIQUE INDEX `UQ_Batches_Dept_Year_Name`(`DepartmentId`, `AcademicYearId`, `BatchName`),
    PRIMARY KEY (`BatchId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Sections` (
    `SectionId` INTEGER NOT NULL AUTO_INCREMENT,
    `BatchId` INTEGER NOT NULL,
    `SectionName` VARCHAR(30) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    INDEX `IX_Sections_BatchId`(`BatchId`),
    UNIQUE INDEX `UQ_Sections_Batch_Name`(`BatchId`, `SectionName`),
    PRIMARY KEY (`SectionId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Students` (
    `StudentId` INTEGER NOT NULL AUTO_INCREMENT,
    `StudentNumber` VARCHAR(30) NOT NULL,
    `FirstName` VARCHAR(50) NOT NULL,
    `MiddleName` VARCHAR(50) NULL,
    `LastName` VARCHAR(50) NOT NULL,
    `SectionId` INTEGER NOT NULL,
    `EnrollmentDate` DATE NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    UNIQUE INDEX `UQ_Students_StudentNumber`(`StudentNumber`),
    INDEX `IX_Students_SectionId`(`SectionId`),
    PRIMARY KEY (`StudentId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Instructors` (
    `InstructorId` INTEGER NOT NULL AUTO_INCREMENT,
    `UserId` INTEGER NOT NULL,
    `EmployeeNumber` VARCHAR(30) NOT NULL,
    `DepartmentId` INTEGER NOT NULL,
    `HireDate` DATE NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    UNIQUE INDEX `UQ_Instructors_UserId`(`UserId`),
    UNIQUE INDEX `UQ_Instructors_EmployeeNumber`(`EmployeeNumber`),
    INDEX `IX_Instructors_DepartmentId`(`DepartmentId`),
    PRIMARY KEY (`InstructorId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Courses` (
    `CourseId` INTEGER NOT NULL AUTO_INCREMENT,
    `DepartmentId` INTEGER NOT NULL,
    `CourseCode` VARCHAR(20) NOT NULL,
    `CourseTitle` VARCHAR(150) NOT NULL,
    `CreditHours` INTEGER NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    INDEX `IX_Courses_DepartmentId`(`DepartmentId`),
    UNIQUE INDEX `UQ_Courses_Dept_Code`(`DepartmentId`, `CourseCode`),
    PRIMARY KEY (`CourseId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `CourseOfferings` (
    `CourseOfferingId` INTEGER NOT NULL AUTO_INCREMENT,
    `CourseId` INTEGER NOT NULL,
    `SemesterId` INTEGER NOT NULL,
    `SectionId` INTEGER NOT NULL,
    `OfferingCode` VARCHAR(30) NOT NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_CourseOfferings_CourseId`(`CourseId`),
    INDEX `IX_CourseOfferings_SemesterId`(`SemesterId`),
    INDEX `IX_CourseOfferings_SectionId`(`SectionId`),
    UNIQUE INDEX `UQ_CourseOfferings_Semester_Code`(`SemesterId`, `OfferingCode`),
    PRIMARY KEY (`CourseOfferingId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `CourseOfferingInstructors` (
    `CourseOfferingId` INTEGER NOT NULL,
    `InstructorId` INTEGER NOT NULL,
    `IsPrimary` BOOLEAN NOT NULL DEFAULT false,
    `AssignedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_CourseOfferingInstructors_InstructorId`(`InstructorId`),
    PRIMARY KEY (`CourseOfferingId`, `InstructorId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `Enrollments` (
    `EnrollmentId` INTEGER NOT NULL AUTO_INCREMENT,
    `CourseOfferingId` INTEGER NOT NULL,
    `StudentId` INTEGER NOT NULL,
    `EnrollmentDate` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),
    `EnrollmentStatus` VARCHAR(20) NOT NULL DEFAULT 'Enrolled',

    INDEX `IX_Enrollments_CourseOfferingId`(`CourseOfferingId`),
    INDEX `IX_Enrollments_StudentId`(`StudentId`),
    UNIQUE INDEX `UQ_Enrollments_Offering_Student`(`CourseOfferingId`, `StudentId`),
    PRIMARY KEY (`EnrollmentId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `ClassSchedules` (
    `ScheduleId` INTEGER NOT NULL AUTO_INCREMENT,
    `CourseOfferingId` INTEGER NOT NULL,
    `DayOfWeek` TINYINT NOT NULL,
    `StartTime` TIME(0) NOT NULL,
    `EndTime` TIME(0) NOT NULL,
    `Room` VARCHAR(50) NULL,
    `EffectiveFrom` DATE NOT NULL,
    `EffectiveTo` DATE NULL,
    `IsActive` BOOLEAN NOT NULL DEFAULT true,

    INDEX `IX_ClassSchedules_CourseOfferingId`(`CourseOfferingId`),
    PRIMARY KEY (`ScheduleId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `AttendanceSessions` (
    `AttendanceSessionId` INTEGER NOT NULL AUTO_INCREMENT,
    `ScheduleId` INTEGER NOT NULL,
    `InstructorId` INTEGER NOT NULL,
    `SessionDate` DATE NOT NULL,
    `StartTime` TIME(0) NOT NULL,
    `EndTime` TIME(0) NULL,
    `SessionStatus` VARCHAR(20) NOT NULL DEFAULT 'Open',
    `CreatedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),
    `CompletedAt` DATETIME(0) NULL,

    INDEX `IX_AttendanceSessions_ScheduleId`(`ScheduleId`),
    INDEX `IX_AttendanceSessions_InstructorId`(`InstructorId`),
    INDEX `IX_AttendanceSessions_SessionDate`(`SessionDate`),
    UNIQUE INDEX `UQ_AttendanceSessions_Schedule_Date`(`ScheduleId`, `SessionDate`),
    PRIMARY KEY (`AttendanceSessionId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `AttendanceRecords` (
    `AttendanceRecordId` INTEGER NOT NULL AUTO_INCREMENT,
    `AttendanceSessionId` INTEGER NOT NULL,
    `EnrollmentId` INTEGER NOT NULL,
    `AttendanceStatus` VARCHAR(20) NOT NULL DEFAULT 'Present',
    `Remarks` VARCHAR(250) NULL,
    `MarkedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_AttendanceRecords_SessionId`(`AttendanceSessionId`),
    INDEX `IX_AttendanceRecords_EnrollmentId`(`EnrollmentId`),
    UNIQUE INDEX `UQ_AttendanceRecords_Session_Enrollment`(`AttendanceSessionId`, `EnrollmentId`),
    PRIMARY KEY (`AttendanceRecordId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- CreateTable
CREATE TABLE `AttendanceChanges` (
    `AttendanceChangeId` INTEGER NOT NULL AUTO_INCREMENT,
    `AttendanceRecordId` INTEGER NOT NULL,
    `ChangedByUserId` INTEGER NOT NULL,
    `PreviousStatus` VARCHAR(20) NOT NULL,
    `NewStatus` VARCHAR(20) NOT NULL,
    `ChangeReason` VARCHAR(250) NOT NULL,
    `ChangedAt` DATETIME(0) NOT NULL DEFAULT CURRENT_TIMESTAMP(0),

    INDEX `IX_AttendanceChanges_RecordId`(`AttendanceRecordId`),
    INDEX `IX_AttendanceChanges_ChangedByUserId`(`ChangedByUserId`),
    PRIMARY KEY (`AttendanceChangeId`)
) DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;

-- AddForeignKey
ALTER TABLE `Departments` ADD CONSTRAINT `Departments_CollegeId_fkey` FOREIGN KEY (`CollegeId`) REFERENCES `Colleges`(`CollegeId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Users` ADD CONSTRAINT `Users_DepartmentId_fkey` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`DepartmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `UserRoles` ADD CONSTRAINT `UserRoles_UserId_fkey` FOREIGN KEY (`UserId`) REFERENCES `Users`(`UserId`) ON DELETE CASCADE ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `UserRoles` ADD CONSTRAINT `UserRoles_RoleId_fkey` FOREIGN KEY (`RoleId`) REFERENCES `Roles`(`RoleId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Semesters` ADD CONSTRAINT `Semesters_AcademicYearId_fkey` FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears`(`AcademicYearId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Semesters` ADD CONSTRAINT `Semesters_DepartmentId_fkey` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`DepartmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Batches` ADD CONSTRAINT `Batches_DepartmentId_fkey` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`DepartmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Batches` ADD CONSTRAINT `Batches_AcademicYearId_fkey` FOREIGN KEY (`AcademicYearId`) REFERENCES `AcademicYears`(`AcademicYearId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Sections` ADD CONSTRAINT `Sections_BatchId_fkey` FOREIGN KEY (`BatchId`) REFERENCES `Batches`(`BatchId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Students` ADD CONSTRAINT `Students_SectionId_fkey` FOREIGN KEY (`SectionId`) REFERENCES `Sections`(`SectionId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Instructors` ADD CONSTRAINT `Instructors_UserId_fkey` FOREIGN KEY (`UserId`) REFERENCES `Users`(`UserId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Instructors` ADD CONSTRAINT `Instructors_DepartmentId_fkey` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`DepartmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Courses` ADD CONSTRAINT `Courses_DepartmentId_fkey` FOREIGN KEY (`DepartmentId`) REFERENCES `Departments`(`DepartmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `CourseOfferings` ADD CONSTRAINT `CourseOfferings_CourseId_fkey` FOREIGN KEY (`CourseId`) REFERENCES `Courses`(`CourseId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `CourseOfferings` ADD CONSTRAINT `CourseOfferings_SemesterId_fkey` FOREIGN KEY (`SemesterId`) REFERENCES `Semesters`(`SemesterId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `CourseOfferings` ADD CONSTRAINT `CourseOfferings_SectionId_fkey` FOREIGN KEY (`SectionId`) REFERENCES `Sections`(`SectionId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `CourseOfferingInstructors` ADD CONSTRAINT `CourseOfferingInstructors_CourseOfferingId_fkey` FOREIGN KEY (`CourseOfferingId`) REFERENCES `CourseOfferings`(`CourseOfferingId`) ON DELETE CASCADE ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `CourseOfferingInstructors` ADD CONSTRAINT `CourseOfferingInstructors_InstructorId_fkey` FOREIGN KEY (`InstructorId`) REFERENCES `Instructors`(`InstructorId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Enrollments` ADD CONSTRAINT `Enrollments_CourseOfferingId_fkey` FOREIGN KEY (`CourseOfferingId`) REFERENCES `CourseOfferings`(`CourseOfferingId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `Enrollments` ADD CONSTRAINT `Enrollments_StudentId_fkey` FOREIGN KEY (`StudentId`) REFERENCES `Students`(`StudentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `ClassSchedules` ADD CONSTRAINT `ClassSchedules_CourseOfferingId_fkey` FOREIGN KEY (`CourseOfferingId`) REFERENCES `CourseOfferings`(`CourseOfferingId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceSessions` ADD CONSTRAINT `AttendanceSessions_ScheduleId_fkey` FOREIGN KEY (`ScheduleId`) REFERENCES `ClassSchedules`(`ScheduleId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceSessions` ADD CONSTRAINT `AttendanceSessions_InstructorId_fkey` FOREIGN KEY (`InstructorId`) REFERENCES `Instructors`(`InstructorId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceRecords` ADD CONSTRAINT `AttendanceRecords_AttendanceSessionId_fkey` FOREIGN KEY (`AttendanceSessionId`) REFERENCES `AttendanceSessions`(`AttendanceSessionId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceRecords` ADD CONSTRAINT `AttendanceRecords_EnrollmentId_fkey` FOREIGN KEY (`EnrollmentId`) REFERENCES `Enrollments`(`EnrollmentId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceChanges` ADD CONSTRAINT `AttendanceChanges_AttendanceRecordId_fkey` FOREIGN KEY (`AttendanceRecordId`) REFERENCES `AttendanceRecords`(`AttendanceRecordId`) ON DELETE RESTRICT ON UPDATE CASCADE;

-- AddForeignKey
ALTER TABLE `AttendanceChanges` ADD CONSTRAINT `AttendanceChanges_ChangedByUserId_fkey` FOREIGN KEY (`ChangedByUserId`) REFERENCES `Users`(`UserId`) ON DELETE RESTRICT ON UPDATE CASCADE;


-- ============================================================================
-- Custom MySQL 8.0.16+ Constraints & Single-Current-AcademicYear Guard
-- (Prisma cannot represent CHECK constraints or conditional unique indexes)
-- ============================================================================

-- Enforce EndDate > StartDate on AcademicYears and at most one current AcademicYear
ALTER TABLE `AcademicYears`
    ADD COLUMN `CurrentYearGuard` TINYINT GENERATED ALWAYS AS (CASE WHEN `IsCurrent` = 1 THEN 1 ELSE NULL END) STORED,
    ADD UNIQUE INDEX `UQ_AcademicYears_SingleCurrent` (`CurrentYearGuard`),
    ADD CONSTRAINT `CHK_AcademicYears_Dates` CHECK (`EndDate` > `StartDate`);

-- Enforce EndDate > StartDate on Semesters
ALTER TABLE `Semesters`
    ADD CONSTRAINT `CHK_Semesters_Dates` CHECK (`EndDate` > `StartDate`);

-- Enforce CreditHours > 0 on Courses
ALTER TABLE `Courses`
    ADD CONSTRAINT `CHK_Courses_CreditHours` CHECK (`CreditHours` > 0);

-- Enforce allowed EnrollmentStatus values
ALTER TABLE `Enrollments`
    ADD CONSTRAINT `CHK_Enrollments_Status` CHECK (`EnrollmentStatus` IN ('Enrolled', 'Dropped', 'Completed'));

-- Enforce ClassSchedules domain constraints
ALTER TABLE `ClassSchedules`
    ADD CONSTRAINT `CHK_ClassSchedules_DayOfWeek` CHECK (`DayOfWeek` BETWEEN 1 AND 7),
    ADD CONSTRAINT `CHK_ClassSchedules_Times` CHECK (`EndTime` > `StartTime`),
    ADD CONSTRAINT `CHK_ClassSchedules_EffectiveDates` CHECK (`EffectiveTo` IS NULL OR `EffectiveTo` >= `EffectiveFrom`);

-- Enforce allowed SessionStatus values
ALTER TABLE `AttendanceSessions`
    ADD CONSTRAINT `CHK_AttendanceSessions_Status` CHECK (`SessionStatus` IN ('Open', 'Completed'));

-- Enforce allowed AttendanceStatus values
ALTER TABLE `AttendanceRecords`
    ADD CONSTRAINT `CHK_AttendanceRecords_Status` CHECK (`AttendanceStatus` IN ('Present', 'Absent', 'Late'));

-- Enforce allowed PreviousStatus and NewStatus values on AttendanceChanges
ALTER TABLE `AttendanceChanges`
    ADD CONSTRAINT `CHK_AttendanceChanges_PreviousStatus` CHECK (`PreviousStatus` IN ('Present', 'Absent', 'Late')),
    ADD CONSTRAINT `CHK_AttendanceChanges_NewStatus` CHECK (`NewStatus` IN ('Present', 'Absent', 'Late'));
