use std::str::FromStr;

use crate::Rotation::{Left, Right};

fn main() {
    // parse input
    let input = include_str!("input.txt").lines();
    let rots: Vec<Rotation> = input
        .map(|s| Rotation::from_str(s))
        .collect::<Result<_, _>>()
        .expect("msg");

    // init zero counter and current state
    let mut dial = Dial::new();

    // run through steps counting zero
    for r in rots {
        dial.apply(r);
    }

    println!("Dial was zero {} times", dial.ends_on_zero_count);
    println!("Dial passes zero {} times", dial.passes_zero_count);
}

#[derive(Debug, Clone, Copy)]
enum Rotation {
    Left(u32),
    Right(u32),
}

impl FromStr for Rotation {
    type Err = String;

    fn from_str(s: &str) -> Result<Self, Self::Err> {
        let (dir, n) = s.split_at(1);
        let n = n.parse().map_err(|e| format!("bad number {n:?}: {e}"))?;
        match dir {
            "L" => Ok(Left(n)),
            "R" => Ok(Right(n)),
            _ => Err(format!("Unknown instruction {s:?}")),
        }
    }
}

struct Dial {
    ends_on_zero_count: u32,
    passes_zero_count: u32,
    position: i32,
}

impl Dial {
    fn new() -> Self {
        Self {
            ends_on_zero_count: 0,
            passes_zero_count: 0,
            position: 50,
        }
    }

    fn apply(&mut self, rotation: Rotation) -> () {
        // move the dial  
        let new_pos = match rotation {
            Left(n) => self.position - n as i32,
            Right(n) => self.position + n as i32,
        }.rem_euclid(100); // this works because rem_euclid handles the negative for us

        // to count zeros we would need div_euclid but its awkward working with negatives
        // instead we can reverse the dial for the left direction and reverse it back
        let (start, n) = match rotation {
            Left(n) => ((100 - self.position) % 100, n), // a mirror
            Right(n) => (self.position, n)
        }; 

        let zero_passes = (start as u32 + n) / 100;


        self.position = new_pos;

        if self.position == 0 {
            self.ends_on_zero_count += 1
        }

        self.passes_zero_count += zero_passes;

        println!("{:?} : Dial points at {}, it pointed at zero {} times", rotation, self.position, zero_passes)
    }
}
