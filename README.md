# Ecom-CLA — E-Commerce API with Clean Architecture

A RESTful API for an e-commerce platform built with ASP.NET Core, 
following Clean Architecture principles.

## Features

### Authentication
- User registration with email verification via OTP
- Login with JWT access token & refresh token
- Forgot password / Reset password via OTP email
- OTP expiration and resend support
- Email delivery powered by Amazon SES (DKIM + DMARC configured)

### Architecture
- Clean Architecture (Api / Application / Domain / Infrastructure / Contracts)
- CQRS pattern with MediatR
- Entity Framework Core

## Tech Stack
- ASP.NET Core (.NET 9)
- Amazon SES — transactional email (OTP, verification)
- JWT Authentication
- Entity Framework Core
- Clean Architecture + CQRS
