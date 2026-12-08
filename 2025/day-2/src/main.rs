use std::{collections::HashSet, str::FromStr};

fn main() {
    // parse the input, split by , and each range has two id split by -
    let input = include_str!("input.txt");
    let ranges: Vec<IdRange> = input
        .split(',')
        .map(|s| IdRange::from_str(s))
        .collect::<Result<_, _>>()
        .expect("failed to parse");

    // for each id split the middle and if lhs == rhs it is invalid
    let mut sum: u64 = 0;
    for r in ranges {
        println!("{:?}", r);
        for id in r.start..=r.end {
            if let Some(n) = is_invalid2(id) {
                println!("{} invalid", id);
                sum += id;
            }
        }
    }

    println!("Sum: {}", sum);
}

fn is_invalid2(id: u64) -> Option<u64> {
    // split number individual digits
    let digits: Vec<String> = id.to_string().chars().map(|c| c.to_string()).collect();
    let len = digits.iter().count();

    // starting from 1 and working up, chunk the digits. if the set of chunks == 1 its a repeating pattern
    for i in 1..=len / 2 {
        if len % i != 0 {
            continue;
        }
        let chunks: Vec<String> = digits.chunks(i).map(|c| c.join("")).collect();
        let set: HashSet<String> = HashSet::from_iter(chunks);
        if set.len() == 1 {
            return Some(id);
        };
    }

    return None;
}

fn is_invalid(id: u64) -> Option<u64> {
    let id_s = id.to_string();
    let len = id_s.len();

    if len % 2 == 0 {
        let (lhs, rhs) = id_s.split_at(len / 2);
        if lhs == rhs {
            return Some(id);
        } else {
            return None;
        }
    } else {
        return None;
    }
}

#[derive(Debug)]
struct IdRange {
    start: u64,
    end: u64,
}

impl FromStr for IdRange {
    type Err = String;

    fn from_str(s: &str) -> Result<Self, Self::Err> {
        let split = s.split_once('-');

        let (s1, s2) = split
            .ok_or(format!("Missing '-' in {split:?}"))
            .map(|(s1, s2)| (s1.parse::<u64>(), s2.parse::<u64>()))?;

        let start = s1.map_err(|e| format!("Bad start {s:?}: {e}"))?;
        let end = s2.map_err(|e| format!("Bad end {s:?}: {e}"))?;

        return Ok(IdRange { start, end });
    }
}

mod tests {
    use super::*;

    #[test]
    fn is_invalid2_test() {
        assert_eq!(is_invalid2(123123123), Some(123123123));
        assert_eq!(is_invalid2(11111), Some(11111));
        assert_eq!(is_invalid2(1012), None);
    }
}
