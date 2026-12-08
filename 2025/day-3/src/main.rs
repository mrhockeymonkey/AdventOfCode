use std::ops::Index;

fn main() {
    println!("Hello, world!");

    let input = include_str!("input.txt");
    let banks: Vec<Bank> = input.lines().map(Bank::from).collect();

    let mut total = 0;
    for bank in banks {
        let max = bank.max_joltage();
        println!("{:?} Max={}", bank, max);
        total += max;
    }

    println!("Total: {}", total);
}

#[derive(Debug)]
struct Bank {
    batteries: Vec<u32>,
}

impl Bank {
    fn max_joltage(&self) -> u32 {
        let len = self.batteries.len();
        let first: u32 = self.batteries[..len - 1]
            .iter()
            .fold(0, |acc, &x| acc.max(x));

        let i = self.batteries.iter().position(|&x| x == first).unwrap();
        let second = self.batteries[i + 1..].iter().fold(0, |acc, &x| acc.max(x));

        return first * 10 + second;
    }
}

impl From<&str> for Bank {
    fn from(s: &str) -> Self {
        let batteries: Vec<u32> = s.chars().map(|c| c.to_digit(10).unwrap()).collect();
        return Bank { batteries };
    }
}
