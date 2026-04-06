erDiagram

    Company {
        int Id
        string Name
        string Country
        string ReportingCurrency
        datetime CreatedAt
    }

    Exchange {
        int Id
        string Code
        string Name
        string Country
        string Currency
        string Timezone
    }

    Listing {
        int Id
        int CompanyId
        int ExchangeId
        string Ticker
        string Currency
        bool IsPrimary
    }

    FinancialPeriod {
        int Id
        int CompanyId
        string PeriodType
        int FiscalYear
        int FiscalQuarter
        date PeriodEndDate
    }

    Metric {
        int Id
        string Code
        string Name
        string Category
        string Unit
    }

    FinancialFact {
        int Id
        int CompanyId
        int PeriodId
        int MetricId
        decimal Value
        string Source
        datetime UpdatedAt
    }

    MarketPrice {
        int Id
        int ListingId
        date Date
        decimal Open
        decimal High
        decimal Low
        decimal Close
        decimal Volume
    }

    Company ||--o{ Listing : has
    Exchange ||--o{ Listing : trades_on

    Company ||--o{ FinancialPeriod : reports

    FinancialPeriod ||--o{ FinancialFact : contains
    Metric ||--o{ FinancialFact : defines

    Listing ||--o{ MarketPrice : has_prices