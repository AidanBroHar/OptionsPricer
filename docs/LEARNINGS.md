# Learnings and decisions

Notes on non-obvious choices made in this codebase and why. Entries are numbered in the order they were made; add new ones at the end with the next number.

---

## 1. `double`, not `decimal`, for prices and model inputs

**Decision:** Strikes, spot, rates, volatility, payoffs and model prices are `double`. Round only when presenting or persisting results.

**Why:**

- **The maths needs it.** Black-Scholes and the binomial tree need `Exp`, `Log`, `Sqrt` and `Pow`, and .NET has none of these for `decimal`. Using `decimal` would mean converting to `double` and back on almost every line, which gives `double` precision anyway.
- **Performance.** `double` arithmetic is done in hardware. `decimal` is done in software and is roughly 10–100× slower. That matters for binomial trees with thousands of steps, implied volatility solved by iteration, and pricing whole chains in parallel.
- **Exactness doesn't help.** `decimal` makes sums of money exact (`0.10 + 0.20 == 0.30`). A model price is an estimate built from estimated inputs such as volatility and rates, so an error of about 1e-15 is far below the model's own uncertainty.

**Consequences:**

- Never compare model outputs with `==`. Tests use a tolerance, e.g. `Assert.Equal(expected, actual, precision)`.
- Inputs are checked for `NaN` and infinity (`Require.Positive`, `Require.Finite`), because `double` lets them spread silently. For example, `Math.Max(NaN, 0)` is `NaN`.
- If the library ever records trades, positions or P&L, use `decimal` at that boundary and convert when values enter the models.

---

## 2. Payoff spot must be 0 or more, while market spot must be greater than 0

**Decision:** `Payoff.Calculate` accepts any `spot >= 0`, but `MarketData.Spot` must be `> 0`. `Payoff.Call` and `Payoff.Put` are private, so every caller goes through the check in `Calculate`.

**Why the two rules differ:**

- **A payoff is evaluated at prices the stock might reach**, such as binomial tree nodes, scenarios and stress tests, not only at the price it trades at now. A stock can go to zero (bankruptcy), and the payoff there is well defined: a put pays its full strike. Rejecting 0 would break valid scenarios.
- **Market spot is a live quote.** A quote of 0 almost certainly means bad data, and the pricers divide by it in `Log(S / K)`, so it is rejected where the data comes in.

**Why check at all:**

- `Math.Max(NaN, 0)` returns `NaN`, so an unchecked `NaN` spot would produce a `NaN` payoff and spread silently through any tree or sum built on it.
- A negative spot can't happen for a stock, but would still produce a plausible-looking payoff, e.g. a put with `K = 100, S = -5` would pay 105.

**Consequences:**

- Pass validated spots into `Calculate`. Don't add public overloads that take raw `(strike, spot)`: two `double` parameters are easy to swap without a compile error.
