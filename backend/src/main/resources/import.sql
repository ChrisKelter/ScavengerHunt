-- ADMIN user
insert into user (username, first_name, last_name, encoded_password) VALUES ('admin', 'Admin', 'Istrator', '$2a$10$UAX93rcb0ux.UfkSUL8wOOKqIxzzV/oWRriGUT/tiwMjyFnRB4y3S');
insert into user_roles values ('admin', 'USER');
insert into user_roles values ('admin', 'ADMIN');
-- Susi Kaufgern
insert into user (username, first_name, last_name, encoded_password) VALUES ('susi', 'Susi', 'Kaufgern', '$2a$10$UAX93rcb0ux.UfkSUL8wOOKqIxzzV/oWRriGUT/tiwMjyFnRB4y3S');
insert into user_roles values ('susi', 'USER');
--Max Mustermann
insert into user (username, first_name, last_name, encoded_password) VALUES ('max', 'Max', 'Mustermann', '$2a$10$UAX93rcb0ux.UfkSUL8wOOKqIxzzV/oWRriGUT/tiwMjyFnRB4y3S');
insert into user_roles values ('max', 'USER');
--
