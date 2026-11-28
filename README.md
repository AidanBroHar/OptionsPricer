# OptionsPricer

A C# library for pricing equity options: Black-Scholes and binomial tree pricing, Greeks, and implied volatility, with a parallel engine for pricing a whole option chain.

**Work in progress:** see the roadmap below.

## Features

- [x] Read and write option contracts as CSV
- [ ] European and American options (Black-Scholes, binomial tree)
- [ ] Greeks: delta, gamma, vega, theta, rho
- [ ] Implied volatility solver
- [ ] Parallel batch pricing of option chains
- [ ] Benchmarks

## Getting started

Requires the .NET 10 SDK.

```bash
git clone https://github.com/AidanBroHar/OptionsPricer.git
cd OptionsPricer
dotnet build
dotnet test
```

## Project structure

```
src/OptionsPricer.Core     Domain models and CSV reading/writing (pricing models to come)
src/OptionsPricer.Cli      Command-line app (optionspricer)
tests/                     Unit tests
```

Planned: `src/OptionsPricer.Engine` for batch pricing of option chains, and `benchmarks/` for performance benchmarks.

## CSV format

One option contract per row, with a header:

```csv
id,type,spot,strike,rate,volatility,expiry_years
AAPL-C-200,call,195.50,200,0.045,0.28,0.25
SPX-P-5800,put,5950,5800,0.045,0.18,0.5
```

- `type` is `call` or `put`, in any case.
- Columns can be in any order, and header names are matched ignoring case.
- Numbers use `.` as the decimal separator, whatever the machine's locale.

## Conventions

- Volatility, rates and dividend yields are decimals (0.20 = 20%).
- Time to expiry is in years, using a 365-day year.

## Roadmap

1. Domain models and payoffs
2. Black-Scholes and binomial tree pricers
3. Greeks
4. Implied volatility
5. Parallel batch pricing and benchmarks
