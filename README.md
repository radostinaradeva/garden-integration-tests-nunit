# Garden Console API - Integration Tests (NUnit)

## Overview
This project contains integration tests for a .NET Console Application that simulates a garden management system. The application manages a collection of plants and supports CRUD operations.

The goal of this project is to validate system behavior through integration testing using NUnit.

## System Description
The GardenConsoleAPI is a console-based .NET application that allows users to manage plants stored in a database.

It supports the following operations:
- Add Plant
- Delete Plant
- List All Plants
- Update Plant
- Find Plant by Food Type

## Testing Scope
The integration tests validate the end-to-end functionality of the system, including:
- Interaction with the database layer
- Business logic validation
- Correct handling of CRUD operations
- Console-based input/output behavior

## Technologies Used
- C# (.NET Framework)
- NUnit
- Integration Testing

## Testing Principles
- Each test is isolated and independent
- Tests use realistic sample data
- Asynchronous operations are handled using `await`
- Validation rules from `ValidationConstants` are respected

## Project Structure
- IntegrationTests.cs → Main test suite
- GardenConsoleAPI → System under test

## Purpose
This project demonstrates practical skills in integration testing, backend validation, and QA automation for .NET applications.

It simulates real-world QA scenarios where full system workflows are tested instead of isolated units.