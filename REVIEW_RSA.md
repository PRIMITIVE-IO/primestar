# Primestar RSA Audit & Modernization Notes

This repository contains the ANTLR4 grammar (`PrimeStar/PrimeStar.g4`) and C# parser library (`PrimeStar.dll`) used by the `prime` Unity code visualization project.

## Summary of Findings in `prime/Program_RSA.txt` and `PrimeStarTest/testprog.txt`

1. **`testprog.txt` line 13:** `(% (* a (^ (power a (/ (- b 1) 2) n) 2)))` is missing the modulus argument `n` for `%` and uses `/` / `quot` / `^` which are not all mapped in `prime/Assets/Parser/Parser.cs` (`TypeMap` only maps `+`, `-`, `*`, `%`, `comp`).
2. **`Program_RSA.txt` `pubkeyGen`:** computes $\phi(n) = (p-1)(q-1)$ instead of the modulus $n = p \cdot q$, and passes $\phi(n)$ into `encrypt`.
3. **`Program_RSA.txt` `primeGen`:** returns `(millerRabin ...)` (boolean `1`) rather than the candidate prime when the test succeeds.
4. **`Program_RSA.txt` `millerRabin` & `witnessLoop`:** ignores round count `k`, uses a fixed base seed that can be `< 2`, inverted branch logic on `x == n - 1`, and `witnessLoop` returns `1` (prime) on exhaustion without verifying `x == n - 1`.
5. **`Program_RSA.txt` `smallestCoprimeTo`:** scans downward from `n - 1` instead of upward from `3`.
6. **Grammar limits for ECC & Lattice Crypto:** `PrimeStar.g4` supports only single `int` literals and no tuples, records, algebraic data types, or `bigint`.

For the full mathematical rewrite in **F#** (covering Miller-Rabin, Prime Factoring / Pollard's Rho, RSA, Finite-Field Elliptic Curves / ECDH, and 2D Lattice Vector Reduction) plus the synchronized Tron visualizers and vertical explainer videos, see [`../prime/PrimeCrypto`](../prime/PrimeCrypto) and [`../prime/docs/PRIMESTAR_REVIEW.md`](../prime/docs/PRIMESTAR_REVIEW.md).

A corrected, Primestar-grammar-compliant reference RSA file is provided in [`PrimeStarTest/rsa_fixed.pstar`](PrimeStarTest/rsa_fixed.pstar).
