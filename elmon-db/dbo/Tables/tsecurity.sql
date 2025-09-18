CREATE TABLE [dbo].[tsecurity] (
    [ObjectID]              NCHAR (10) NULL,
    [object_name]           NCHAR (10) NULL,
    [DT]                    DATETIME   NULL,
    [EventProcessedUtcTime] DATETIME   NULL,
    [EventEnqueuedUtcTime]  DATETIME   NULL,
    [DoorOpen]              INT        NULL,
    [DoorClosed]            INT        NULL
);


GO