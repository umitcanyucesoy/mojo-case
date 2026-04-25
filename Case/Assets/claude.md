# CLAUDE.md - Project Architecture & Coding Guidelines

This document outlines the architectural standards, coding principles, and communication protocols for this Unity project. Whenever you (Claude/AI) access this project, you must strictly adhere to the rules defined below.

## 1. Core Architecture & Initialization
* **GameBootstrapper:** This is the absolute entry point of the game. It is responsible for starting the game, initializing all interfaces, and setting up the services.
* **MonoBehaviour Usage:** Controllers and standard scripts can be `MonoBehaviour`. However, Services must **never** be `MonoBehaviour`.

## 2. Service Locator Pattern
* We use the **Service Locator** pattern strictly for global, large-scale systems, not for specific game mechanics.
* **Examples of Services:** `PoolService`, `SaveService`, `InputService`, `GridService`, `ParticleService`, etc.
* **Lifecycle:** Services do not inherit from MonoBehaviour. They are created and managed via an `Init` process directly inside the `GameBootstrapper`.

## 3. Controllers and Game Mechanics
* **Separation of Concerns:** Game mechanics are managed exclusively by **Controllers**. 
* **Controller vs. View/Base Script:** * *Example:* A `BoxController` will handle all the complex logic, mechanic flows, and state management related to boxes.
    * The `Box` script will act as the foundational base script, handling simple atomic operations like its own initialization, color assignments, and basic setup.
* **Inter-Controller Communication:** Controllers must never communicate through direct concrete references. All communication between controllers must be established via **Interfaces** (e.g., communicating via `IBoxController`).

## 4. Object-Oriented Programming (OOP) & SOLID
* **Deep OOP:** We utilize deep OOP concepts. The use of `abstract` classes and `interface` structures is highly expected and required.
* **SOLID Principles:** Every piece of code written must strictly adhere to SOLID principles.

## 5. Design Patterns
We actively use structural and behavioral design patterns to solve problems cleanly:
* **Strategy Pattern:** Will be used frequently, as it is essential for almost every mechanic in the game to allow interchangeable behaviors.
* **State Pattern:** Used for managing states seamlessly.
* **Factory Pattern:** Used for object creation processes.

## 6. EventBus System
* **Architecture:** We use an EventBus system with a Publisher/Subscriber relationship for decoupled communication.
* **GameEvents:** When an event occurs, the events must be published and instantiated as `struct`s within the `GameEvents` script.
* **Constraint:** Do NOT make everything an event. The EventBus should only be used for necessary, global, or decoupled reactions, not for direct, simple method calls.

## 7. Asynchronous Programming
* **UniTask:** We strictly use **UniTask** for all `async/await` operations. This is mandatory because UniTask is `struct`-based and provides zero-allocation asynchronous operations in Unity. Do not use standard `Task` or `Coroutine` unless absolutely unavoidable.

## 8. Data & Logic Separation
* **Scriptable Objects:** We will continuously use `ScriptableObject`s to maintain a strict separation between Data and Logic.

## 9. Performance & Big-O Notation (CRITICAL AI INSTRUCTION)
* **Big-O Awareness:** You must pay extreme attention to Big-O time complexity.
* **Example:** If a queue logic is needed, use `Queue`. Do not use `List.Contains` which is O(n); instead, propose a `HashSet` which is O(1).
* **Collaboration Rule:** DO NOT blindly implement data structures. Before writing the implementation, you must discuss the data structure selection with me. We will ALWAYS discuss and evaluate the Big-O complexity together before finalizing the code.