db = db.getSiblingDB('admin');
db.auth(process.env.MONGO_INITDB_ROOT_USERNAME, process.env.MONGO_INITDB_ROOT_PASSWORD);
db = db.getSiblingDB('booksdb');
db.createUser({
  user: 'bookuser',
  pwd: 'bookpassword',
  roles: [{ role: 'readWrite', db: 'booksdb' }],
  mechanisms: ['SCRAM-SHA-256']
});
print('✅ Пользователь bookuser создан');