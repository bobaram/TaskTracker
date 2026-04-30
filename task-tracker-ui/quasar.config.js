const { configure } = require('quasar/wrappers')

module.exports = configure(function () {
  return {
    boot: [],

    css: ['app.scss'],

    extras: ['material-icons'],

    build: {
      target: {
        browser: ['es2019', 'edge88', 'firefox78', 'chrome87', 'safari13.1'],
        node: 'node20'
      },
      vueRouterMode: 'hash'
    },

    devServer: {
      port: 9000,
      proxy: {
        '/api': {
          target: 'http://localhost:5256',
          changeOrigin: true,
          secure: false
        }
      }
    },

    framework: {
      config: {},
      plugins: ['Notify', 'Dialog', 'Loading']
    }
  }
})
