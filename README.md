# PrimeStar — Functional S-Expression Grammar for Prime

[![Grammar: ANTLR4](https://img.shields.io/badge/Parser-ANTLR4%20(C%23)-58D5FF?style=flat-square)](PrimeStar/PrimeStar.g4)
[![Visualizer: PRIMITIVE-IO/prime](https://img.shields.io/badge/Visualizer-PRIMITIVE--IO%2Fprime-6BFFC7?style=flat-square)](https://github.com/PRIMITIVE-IO/prime)

**PrimeStar** (`prime*`) is the functional, Lisp-inspired S-expression language and ANTLR4 parser built to power the **[Prime](https://github.com/PRIMITIVE-IO/prime)** 3D/VR radial functional code visualizer.

Each `obj` in PrimeStar maps directly onto a glowing Eukaryotic cell in Prime—with immutable `val` declarations orbiting its nucleus, `private def` functions on its inner membrane, `public def` functions on its outer membrane, and three-way `comp` branches driving bit-level visual machines.

<p align="center">
  <img src="docs/media/primestar_radial_rsa.gif" alt="Prime Radial Eukaryotic Topology for RSA" width="320"/>
  <br/>
  <sub>Radial TRON visualization of the audited RSA architecture in <a href="https://github.com/PRIMITIVE-IO/prime">PRIMITIVE-IO/prime</a>.</sub>
</p>

---

## Language Overview (`PrimeStar.g4`)

```antlr
program      : (functionDecl | object)+ ;
object       : '(' 'obj' ID (valDecl | functionDecl)* ')' ;
valDecl      : '(' 'val' ID INT ')' ;
functionDecl : '(' privacyInd 'def' ID ('[' params ']')? expr ')' ;
expr         : '(' 'let' '[' bindings ']' expr ')'
             | '(' expr* ')'
             | OP | ID | ID '.' ID | INT ;
privacyInd   : 'public' | 'private' ;
OP           : '+' | '-' | '*' | '|' | '&' | '=' | '!' | '<' | '>' | '%' | '^' | 'if' | 'comp' ;
```

### Core Constructs
- **Objects (`obj`)**: Encapsulate constants (`val`) and `public` / `private` pure functions.
- **Scoped Calls (`Obj.fn`)**: Route inter-cell conduits directly between object membranes.
- **Three-Way Comparison (`comp`)**: `(comp a b <lt-expr> <eq-expr> <gt-expr>)` maps to Prime's diamond `CompGC` comparator machine.
- **Local Bindings (`let`)**: `(let [x expr1, y expr2] body)` binds intermediate values without redundant recomputation.

---

## RSA Audit & Modernization

As part of **Prime 2.0**, the original Primestar RSA implementation (`prime/Program_RSA.txt` and `PrimeStarTest/testprog.txt`) was audited line by line:

- **[`REVIEW_RSA.md`](REVIEW_RSA.md)** — Documents 7 correctness and runtime defects in the original RSA demo (modulus vs. totient confusion, `primeGen` returning boolean `1`, Miller-Rabin witness loop inversion, downward coprime scan, missing modulus in `testprog.txt`, and scalar-only `int` grammar limits).
- **[`PrimeStarTest/rsa_fixed.pstar`](PrimeStarTest/rsa_fixed.pstar)** — A corrected, `PrimeStar.g4`-compliant reference RSA implementation using `let` bindings, proper $N = p \cdot q$ vs. $\phi(N) = (p-1)(q-1)$ separation, valid Miller-Rabin witness checks, and full encrypt → decrypt verification.
- **Pure F# 2.0 Successor** — To support arbitrary-precision `bigint`, algebraic data types for elliptic curve points (`Infinity | Point of bigint * bigint`), and lattice vectors, the modernized implementation lives in **[`PRIMITIVE-IO/prime/PrimeCrypto`](https://github.com/PRIMITIVE-IO/prime/tree/main/PrimeCrypto)**.

---

## Repository Structure

| Path | Description |
| --- | --- |
| [`PrimeStar/PrimeStar.g4`](PrimeStar/PrimeStar.g4) | ANTLR4 grammar definition for PrimeStar |
| [`PrimeStar/Generated/`](PrimeStar/Generated/) | Generated ANTLR4 C# lexer, parser, listener, and visitor classes |
| [`PrimeStar/PrimeStar.csproj`](PrimeStar/PrimeStar.csproj) | .NET class library project |
| [`PrimeStarTest/rsa_fixed.pstar`](PrimeStarTest/rsa_fixed.pstar) | Reviewed & mathematically fixed Primestar RSA reference |
| [`PrimeStarTest/testprog.txt`](PrimeStarTest/testprog.txt) | Original early PrimeStar modular power / inverse prototype |
| [`REVIEW_RSA.md`](REVIEW_RSA.md) | Audit findings & modernization notes |
