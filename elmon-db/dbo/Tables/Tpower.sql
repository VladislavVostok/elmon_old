CREATE TABLE [dbo].[Tpower] (
    [ObjectID]              NCHAR (10) NULL,
    [object_name]           NCHAR (10) NULL,
    [DT]                    DATETIME   NULL,
    [EventProcessedUtcTime] DATETIME   NULL,
    [EventEnqueuedUtcTime]  DATETIME   NULL,
    [in0a]                  INT        NULL,
    [in0b]                  INT        NULL,
    [in0c]                  INT        NULL,
    [in1a]                  INT        NULL,
    [in1b]                  INT        NULL,
    [in1c]                  INT        NULL,
    [out1a]                 INT        NULL,
    [out1b]                 INT        NULL,
    [out1c]                 INT        NULL,
    [out2a]                 INT        NULL,
    [out2b]                 INT        NULL,
    [out2c]                 INT        NULL,
    [out3a]                 INT        NULL,
    [out3b]                 INT        NULL,
    [out3c]                 INT        NULL,
    [leak]                  INT        NULL,
    [leakmin]               INT        NULL,
    [leakmax]               INT        NULL
);


GO
