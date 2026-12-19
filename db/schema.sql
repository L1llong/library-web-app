-- ============================================================
-- Схема PostgreSQL для АИС "БиблиоКонтроль"
-- ============================================================

DROP TABLE IF EXISTS book_requests CASCADE;
DROP TABLE IF EXISTS books CASCADE;
DROP TABLE IF EXISTS users CASCADE;
DROP TABLE IF EXISTS statuses CASCADE;
DROP TABLE IF EXISTS roles CASCADE;

CREATE TABLE roles (
    id                integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    code              varchar(50) NOT NULL UNIQUE,
    name              varchar(100) NOT NULL
);

CREATE TABLE statuses (
    id                integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    code              varchar(50) NOT NULL UNIQUE,
    name              varchar(100) NOT NULL
);

CREATE TABLE users (
    id                integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    login             varchar(50) NOT NULL UNIQUE,
    password_hash     varchar(255) NOT NULL,
    role_id           integer NOT NULL REFERENCES roles (id)
);

CREATE TABLE books (
    id                integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    title             varchar(200) NOT NULL,
    author            varchar(200) NOT NULL,
    isbn              varchar(20) NOT NULL UNIQUE,
    year              integer NOT NULL,
    genre             varchar(100) NOT NULL,
    total_copies      integer NOT NULL CHECK (total_copies >= 0),
    available_copies  integer NOT NULL CHECK (available_copies >= 0)
);

CREATE TABLE book_requests (
    id                  integer PRIMARY KEY GENERATED ALWAYS AS IDENTITY,
    number              varchar(50) NOT NULL UNIQUE,
    title               varchar(200) NOT NULL,
    description         varchar(500) NOT NULL,
    book_id             integer NOT NULL REFERENCES books (id),
    status_id           integer NOT NULL REFERENCES statuses (id),
    created_by_user_id  integer NOT NULL REFERENCES users (id),
    assignee_user_id    integer NULL REFERENCES users (id),
    created_at          timestamptz NOT NULL DEFAULT now(),
    updated_at          timestamptz NOT NULL DEFAULT now()
);

CREATE INDEX users_role_id_idx ON users (role_id);
CREATE INDEX book_requests_status_id_idx ON book_requests (status_id);
CREATE INDEX book_requests_book_id_idx ON book_requests (book_id);
CREATE INDEX book_requests_created_at_idx ON book_requests (created_at);
