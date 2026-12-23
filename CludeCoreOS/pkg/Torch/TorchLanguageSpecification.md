# Torch Language Specification

**Torch 0.9.9**  
**CludeCore OS 2.0 · Patch 28**

---

## Introduction

Torch is the built-in programming language of CludeCore OS, written in C#. It is an interpreted, line-based scripting language: one line is one instruction, and no build step is needed.

Torch is made for automating the system. It offers typed variables, loops, user functions, a large built-in library, and direct access to the CludeCore shell. You can use it interactively at the shell prompt or save programs as `.tch` files.

## Contents

1. [Getting started](#1-getting-started)
2. [Interactive mode (REPL)](#2-interactive-mode-repl)
3. [Variables](#3-variables)
4. [Expressions and functions](#4-expressions-and-functions)
5. [Loops](#5-loops)
6. [User functions](#6-user-functions)
7. [The `end` instruction](#7-the-end-instruction)
8. [Shell interface](#8-shell-interface)
9. [Function reference](#9-function-reference)

---

## 1. Getting started

Create a file named `hello.tch`:

```torch
# hello.tch
string name
$name = input(Your name: )
echo(Hello $name)
```

### Commands

| Command | Description |
|---|---|
| `torch hello.tch` | Run a script |
| `;hello.tch` | Run a script |
| `torch` | Show the Torch version |
| `torch new` | Clear Torch memory |
| `torch help byname` | List functions by name |
| `torch help bygroup` | List functions by group |
| `torch help <name>` | Show help for one function |
| `torch spec` | Show the Torch language specification |
| `torch startup <file>` | Set the startup script |
| `torch startup reset` | Clear the startup script |

### Basic rules

- Commands are case-sensitive, and leading spaces are ignored.
- A line starting with `#` is a comment.
- An error stops execution and reports the line number.
- With High Security on, script files are scanned before they run.
- The `.debug;` command opens debugging tools.

## 2. Interactive mode (REPL)

Any input at the CludeCore prompt that is not a shell command is executed as a line of Torch. Variables and functions stay in memory until you run `torch new` or run a script file.

```torch
torch new
num x
$x = 6 * 7
echo($x)
```

Output:

```text
42
```

### The buffer: multi-line programs

Type `buffer`, enter your program line by line, then run it.

```torch
torch new
buffer
num i
$i = 1
loop($i : 3 : 1)
    echo($i)
end.loop
.run;
```

Output: `1 2 3` on separate lines.

### Buffer commands

| Command | Description |
|---|---|
| `.run;` | Run the buffer and leave it |
| `.list;` | Show the lines with numbers |
| `.new;` | Empty the buffer |
| `.exit;` | Leave without running |

## 3. Variables

```torch
num total
string name
bool ready

$total = 10
$total += 5
$name = CJ
$ready = true
echo($name $total $ready)
```

Output:

```text
CJ 15 true
```

### Variable types

| Type | Value | `+=` |
|---|---|---|
| `num` | Number or math expression | Adds |
| `string` | Text, without quotes | Joins |
| `bool` | `true` or `false` | Not allowed |

### Variable rules

- Put a space after `=` and `+=`.
- All variables are global. Give a variable a value before reading it.
- A name can be declared once. Declaring inside a loop or function is allowed, but running that declaration a second time is an error, so declare at the top.
- Names cannot be only digits or `_`, or contain special characters.
- Reserved names: `string`, `num`, `bool`, `pwd`, `home`, `desktop`, `result`.

## 4. Expressions and functions

A `num` variable evaluates math directly:

```torch
num a b
$a = 7
$b = ($a + 2) * 3
echo($b)
# output is 27
$b = $a % 2
echo($b)
```

Output:

```text
1
```

In text, `$varname` is replaced by the value of the variable, `\n` starts a new line, and `$pwd` is the current path.

```torch
num p r
bool big
$p = math.pow(2,4)
$r = math.sqrt($p)
$big = compare($p > 10)
echo($r $big)
```

Output:

```text
4 true
```

Commas separate arguments, so take care with commas inside text.

## 5. Loops

Form:

```torch
loop($variable : end : step)
    ...
end.loop
```

The current value of the variable is the start, and `end` is included.

```torch
num i
$i = 1
loop($i : 10 : 2)
    echo($i)
end.loop
echo(Final value: $i)
```

Output: `1 3 5 7 9` on separate lines, then `Final value: 10`.

### Nested loops

```torch
num i j p
$i = 1
$j = 1
loop($i : 3 : 1)
    loop($j : 3 : 1)
        $p = $i * $j
        echow($p )
    end.loop
    echo()
end.loop
```

Output:

```text
1 2 3
2 4 6
3 6 9
```

### Loop rules

- A negative step counts down.
- A zero step, or a step in the wrong direction, is an error to prevent infinite loops.
- Values are converted to integers.
- The final variable value is equal to `end`, regardless of how it changes inside the loop.
- `end` and `step` are read once, when the loop starts.
- The limit is 100 million iterations.

## 6. User functions

```torch
num n answer

fn square($n)
    $answer = $n * $n
end.fn

square(4)
echo($answer)
```

Output:

```text
16
```

### Function rules

- Parentheses are always required.
- Parameters are global variables, declared before the `fn` line.
- Use letters and `_` in function names. Built-in command names are reserved.
- A function can be called above its definition.
- Define functions at the top level. Recursion is blocked.

## 7. The `end` instruction

The `end` instruction has different effects depending on where it is used:

| Where | Effect |
|---|---|
| Main body | Ends the script |
| Inside a function | Returns from the function |
| Inside a loop | Skips to the next iteration |

Example:

```torch
num i

fn hello()
    echo(inside function)
    end
    echo(never printed)
end.fn

$i = 1
loop($i : 2 : 1)
    echo(inside loop)
    end
    echo(never printed)
end.loop

hello()
echo(done)
end
echo(never printed)
```

Output: `inside loop` twice, then `inside function`, then `done`.

## 8. Shell interface

The shell interface works like an API to the whole operating system: a script can use CludeCore commands for files, text search, math, networking, compression, process information, backups, and more, without Torch needing its own function for each.

In a script, start a line with `>`:

```torch
string name
$name = report
>makedir $name
>ls
```

### Passing data

- Torch variables are substituted before the command runs.
- `&` chains several commands on one line.
- Many commands save their output in `$result`, which a later command can use.

```torch
>date
>echo Today is $result
>date & echo Again: $result
```

### Shell placeholders

| Placeholder | Meaning |
|---|---|
| `$pwd` | Current folder |
| `$home` | Home folder |
| `$desktop` | Windows desktop folder |
| `$result` | Output of the last command that set it |

`$home`, `$desktop`, and `$result` are expanded by the shell, so use them in `>` commands that take arguments.

### Commands blocked from scripts

The following commands are blocked from scripts:

`cs`, `brix`, `reg`, `registry`, `notepad`, `kill`, `reboot`, `restart`, `exit`, `torch`, `;`, `buffer`, `restorepoint`, `backup`, `highsecurity`.

High Security mode also disables some commands.

## 9. Function reference

Functions with a **Returns** value go on the right side of `=` or `+=`. The others are written alone on a line.

To see all functions, enter `torch help byname` or `torch help bygroup`.
