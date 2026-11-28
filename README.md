# OptionsPricer

A C# library for pricing equity options: Black-Scholes and binomial tree pricing, Greeks, and implied volatility, with a parallel engine for pricing a whole option chain.

**Work in progress:** see the roadmap below.

## Features

- [ ] Import option chains from CSV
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
src/OptionsPricer.Core     Domain models (pricing models to come)
src/OptionsPricer.Cli      Command-line app (optionspricer)
tests/                     Unit tests
```

Planned: `src/OptionsPricer.Engine` for batch pricing of option chains, and `benchmarks/` for performance benchmarks.

## CSV format (planned)

Option chains will be imported from CSV, one quote per row:

```csv
type,strike,expiry,bid,ask,spot
call,95,2027-01-15,7.10,7.30,101.20
call,100,2027-01-15,3.90,4.05,101.20
put,100,2027-01-15,2.40,2.55,101.20
```

## Conventions

- Volatility, rates and dividend yields are decimals (0.20 = 20%).
- Time to expiry is in years, using a 365-day year.

## Roadmap

1. Domain models and payoffs
2. Black-Scholes and binomial tree pricers
3. Greeks
4. Implied volatility
5. Parallel batch pricing and benchmarks
