# 2025 Review/Hihlights

## Day 1

In order to count how many times you pass a point on a circle (modulo) forward is easy.

But in rust -9 % 3 = -3 becuase % is a remainder operator.

To deal with negatives you can reverse the clock, move and reverse back

```rs
let (start, n) = match rotation {
    Left(n) => ((100 - self.position) % 100, n), // a mirror
    Right(n) => (self.position, n)
}; 

let zero_passes = (start + n) / 100; // then reverse back if you need the position or use rem_euclid
```

## Day 2

