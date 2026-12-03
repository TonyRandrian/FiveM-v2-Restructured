fx_version 'cerulean'
game 'gta5'

name 'afov_metabolism'
description 'Metabolism: vitals, needs, body health'
version '0.1.0'

server_script 'server/Afov.Metabolism.Server.net.dll'
client_script 'client/Afov.Metabolism.Client.net.dll'

ui_page 'ui/index.html'

files {
    'client/*.dll',
    'ui/index.html',
    'ui/assets/*',
}