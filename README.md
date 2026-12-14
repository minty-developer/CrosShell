# Minty Shell

**A unified shell environment designed to bring commands and development tools together.**

[English](#english) | [한국어](#한국어) | [日本語](#日本語) | [简体中文](#简体中文)

---

# English

## Introduction

Minty Shell is a shell project that aims to integrate various working environments and functionalities into a unified command-line interface.

Initially developed for Windows, the project aims to support multiple operating systems while maintaining consistent commands and user experiences.

## Motivation

Working environments and tools are often scattered across different applications and interfaces.

Minty Shell was started with the goal of bringing these separate environments and functionalities together, making them easier and more convenient to use through a unified interface.

## Architecture

Minty Shell consists of a main application and several independent modules.

- **MShell** — The main application responsible for receiving and processing user commands.
- **Modules** — Independent programs launched by MShell to provide specific functionalities.

Each module runs as a separate process. MShell manages their execution and redirects their output to the main console.

## Technology

- Language: C#
- Framework: .NET 10
- Initial development platform: Windows

## Development Status

Minty Shell is currently in its early development stage.

Its architecture and functionality are still evolving, and new features will be introduced as development progresses.

## Roadmap

- Expand built-in commands and functionalities.
- Improve module management.
- Improve installation and distribution processes.
- Explore cross-platform support.
- Unify commands and user experience across supported platforms.

---

# 한국어

## 프로젝트 소개

Minty Shell은 다양한 작업 환경과 기능을 하나의 명령어 인터페이스로 통합하는 것을 목표로 하는 Shell 프로젝트입니다.

Windows 환경에서 개발을 시작했으며, 향후 여러 운영체제에서도 일관된 명령어와 사용자 경험을 제공하는 것을 목표로 합니다.

## 개발 목적

작업 환경과 도구들은 여러 프로그램과 인터페이스에 분산되어 있는 경우가 많습니다.

Minty Shell은 이러한 환경과 기능을 하나로 모아 더욱 편리하게 사용할 수 있도록 만들고자 시작한 프로젝트입니다.

## 아키텍처

Minty Shell은 메인 프로그램과 여러 독립적인 모듈로 구성됩니다.

- **MShell** — 사용자의 명령어를 입력받고 처리하는 메인 프로그램입니다.
- **Modules** — 특정 기능을 제공하며 MShell에 의해 실행되는 독립 프로그램입니다.

각 모듈은 별도의 프로세스로 실행됩니다. MShell은 모듈의 실행을 관리하고 출력 결과를 메인 콘솔로 전달합니다.

## 기술 스택

- 언어: C#
- 프레임워크: .NET 10
- 초기 개발 플랫폼: Windows

## 개발 현황

Minty Shell은 현재 초기 개발 단계에 있습니다.

프로젝트의 구조와 기능은 계속 발전하고 있으며, 개발이 진행됨에 따라 새로운 기능이 추가될 예정입니다.

## 개발 로드맵

- 내장 명령어 및 기능 확장
- 모듈 관리 기능 개선
- 설치 및 배포 과정 개선
- 크로스 플랫폼 지원 검토 및 개발
- 지원하는 운영체제 간 명령어와 사용자 경험 통일

---

# 日本語

## プロジェクト紹介

Minty Shellは、さまざまな作業環境や機能を一つのコマンドラインインターフェースに統合することを目指すShellプロジェクトです。

Windows環境で開発を開始し、将来的には複数のOSで一貫したコマンドとユーザー体験を提供することを目指しています。

## 開発の目的

作業環境やツールは、複数のアプリケーションやインターフェースに分散していることがあります。

Minty Shellは、それらの環境や機能を一つにまとめ、より便利に利用できるようにすることを目的として開発を開始しました。

## アーキテクチャ

Minty Shellは、メインプログラムと複数の独立したモジュールで構成されています。

- **MShell** — ユーザーのコマンドを受け取り、処理するメインプログラムです。
- **Modules** — 特定の機能を提供し、MShellによって実行される独立したプログラムです。

各モジュールは独立したプロセスとして実行されます。MShellは各モジュールの実行を管理し、その出力をメインコンソールに転送します。

## 技術スタック

- 言語：C#
- フレームワーク：.NET 10
- 初期開発環境：Windows

## 開発状況

Minty Shellは現在、初期開発段階にあります。

プロジェクトの構造や機能は現在も発展しており、開発の進行に合わせて新しい機能を追加していく予定です。

## 開発ロードマップ

- 組み込みコマンドと機能の拡張
- モジュール管理機能の改善
- インストールおよび配布プロセスの改善
- クロスプラットフォーム対応の検討と開発
- 対応OS間でのコマンドとユーザー体験の統一

---

# 简体中文

## 项目介绍

Minty Shell 是一个旨在将各种工作环境和功能整合到统一命令行界面中的 Shell 项目。

项目最初在 Windows 环境下开发，未来计划支持多个操作系统，并在不同平台上提供一致的命令和用户体验。

## 开发目的

工作环境和工具通常分散在不同的应用程序和界面中。

Minty Shell 旨在将这些分散的环境和功能整合起来，让用户能够通过统一的界面更加方便地使用它们。

## 架构

Minty Shell 由一个主程序和多个独立模块组成。

- **MShell** — 负责接收和处理用户命令的主程序。
- **Modules** — 由 MShell 启动、用于提供特定功能的独立程序。

每个模块都作为独立进程运行。MShell 负责管理模块的执行，并将其输出传递到主控制台。

## 技术栈

- 编程语言：C#
- 框架：.NET 10
- 初始开发平台：Windows

## 开发状态

Minty Shell 目前处于早期开发阶段。

项目的架构和功能仍在不断完善中，随着开发的推进，未来将逐步加入更多功能。

## 开发路线图

- 扩展内置命令和功能
- 改进模块管理
- 改进安装和分发流程
- 探索并开发跨平台支持
- 统一不同操作系统上的命令和用户体验