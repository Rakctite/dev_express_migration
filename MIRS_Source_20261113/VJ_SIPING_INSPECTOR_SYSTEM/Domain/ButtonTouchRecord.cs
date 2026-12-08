namespace VJ_SIPING_INSPECTOR_SYSTEM.Domain;

// Audit snapshot taken before a touch changes the current inspection selections.
public sealed record ButtonTouchRecord(
    DateTimeOffset TouchedAt,
    string Workstation,
    string Mode,
    string Group,
    string Button,
    string ProgressBefore,
    string LineBefore,
    string MachineBefore,
    string RobotBefore,
    string ModelBefore,
    string SizeBefore,
    string SideBefore,
    string IssueCodesBefore);
